module QuizForm

open System.Drawing
open System.Windows.Forms
open Domain
open QuestionBank

// ------------------------------------------------------------
// The Windows Forms window: welcome screen, question screen and results screen
// ------------------------------------------------------------

// The quiz state and the player's name change while the program runs,
// so they are mutable variables (Section 2). Every new state comes from QuizFlow.
let mutable quizState = QuizFlow.startQuiz ()
let mutable playerName = "Guest"

// The controls the program and the tests need (a Record of controls).
type QuizWindow =
    { Form: Form
      WelcomePanel: Panel
      QuizPanel: Panel
      ResultsPanel: Panel
      NameBox: TextBox
      StartButton: Button
      ProgressLabel: Label
      ScoreLabel: Label
      QuestionLabel: Label
      OptionButtons: Map<int, RadioButton>
      AnswerBox: TextBox
      FeedbackLabel: Label
      SkipButton: Button
      SubmitButton: Button
      NextButton: Button
      ResultTitle: Label
      ResultScore: Label
      ResultGrade: Label
      TopicsLabel: Label
      Grid: DataGridView
      RetakeButton: Button
      NewPlayerButton: Button
      ExitButton: Button }

// Helper functions that create controls. Position and size are tuples (Section 3).
let makeLabel (name: string) (text: string) (x, y) (width, height) (size: int) (bold: bool) (color: Color) =
    let label = new Label()
    label.Name <- name
    label.Text <- text
    label.Location <- Point(x, y)
    label.Size <- Size(width, height)
    label.Font <- Theme.font size bold
    label.ForeColor <- color
    label

let makeButton (name: string) (text: string) (x, y) (width, height) (primary: bool) =
    let button = new Button()
    button.Name <- name
    button.Text <- text
    button.Location <- Point(x, y)
    button.Size <- Size(width, height)
    button.Font <- Theme.font 11 true
    button.FlatStyle <- FlatStyle.Flat
    button.Cursor <- Cursors.Hand

    if primary then
        button.BackColor <- Theme.accent
        button.ForeColor <- Color.White
        button.FlatAppearance.BorderSize <- 0
    else
        button.BackColor <- Color.White
        button.ForeColor <- Theme.header

    button

let makePanel (name: string) =
    let panel = new Panel()
    panel.Name <- name
    panel.Location <- Point(0, 60)
    panel.Size <- Size(900, 560)
    panel.BackColor <- Theme.background
    panel

let makeOptionButton (index: int) =
    let button = new RadioButton()
    button.Name <- "option" + index.ToString()
    button.Location <- Point(70, 190 + index * 46)
    button.Size <- Size(760, 38)
    button.Font <- Theme.font 12 false
    button.ForeColor <- Theme.text
    button.Cursor <- Cursors.Hand
    button

let createQuizWindow () =
    let maxPoints = Scoring.maxScore questionList

    let form = new Form()
    form.Name <- "QuizForm"
    form.Text <- "F# Quiz Application"
    form.ClientSize <- Size(900, 620)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false
    form.BackColor <- Theme.background

    // ---------- header ----------
    let header = new Panel()
    header.Location <- Point(0, 0)
    header.Size <- Size(900, 60)
    header.BackColor <- Theme.header
    header.Controls.Add(makeLabel "headerTitle" "F# Quiz Application" (24, 12) (500, 36) 18 true Color.White)
    let headerInfo = makeLabel "headerInfo" "PL-3 Project" (676, 20) (200, 24) 10 false (Color.FromArgb(191, 219, 254))
    headerInfo.TextAlign <- ContentAlignment.MiddleRight
    header.Controls.Add(headerInfo)

    // ---------- welcome screen ----------
    let welcomePanel = makePanel "welcomePanel"
    let multipleChoiceCount = count multipleChoiceQuestions
    let writtenCount = count writtenQuestions

    let infoText =
        totalQuestions.ToString() + " questions   •   " + multipleChoiceCount.ToString() + " multiple-choice   •   "
        + writtenCount.ToString() + " written   •   " + Results.pointsText maxPoints + " in total"

    let rulesText =
        "•  Multiple-choice: pick one option, then press Submit Answer.\n"
        + "•  Written: type your answer. Capital letters and extra spaces do not matter.\n"
        + "•  Your score is updated after every answer. You can also skip a question.\n"
        + "•  At the end you see your grade and all the correct answers (pass mark: 50%)."

    let welcomeTitle = makeLabel "welcomeTitleLabel" "Welcome to the F# Quiz!" (70, 40) (760, 44) 20 true Theme.header
    let welcomeInfo = makeLabel "welcomeInfoLabel" infoText (70, 92) (760, 28) 11 false Theme.muted
    let welcomeRules = makeLabel "welcomeRulesLabel" rulesText (70, 140) (760, 110) 10 false Theme.text
    let nameLabel = makeLabel "nameLabel" "Your name:" (70, 270) (300, 26) 11 true Theme.text
    let nameBox = new TextBox()
    nameBox.Name <- "nameTextBox"
    nameBox.Location <- Point(70, 300)
    nameBox.Size <- Size(340, 32)
    nameBox.MaxLength <- 40
    nameBox.Font <- Theme.font 12 false
    let startButton = makeButton "startButton" "Start Quiz  ▶" (70, 360) (200, 46) true

    welcomePanel.Controls.Add(welcomeTitle)
    welcomePanel.Controls.Add(welcomeInfo)
    welcomePanel.Controls.Add(welcomeRules)
    welcomePanel.Controls.Add(nameLabel)
    welcomePanel.Controls.Add(nameBox)
    welcomePanel.Controls.Add(startButton)

    // ---------- question screen ----------
    let quizPanel = makePanel "quizPanel"
    let progressLabel = makeLabel "progressLabel" "" (40, 20) (400, 28) 12 true Theme.header
    let scoreLabel = makeLabel "scoreLabel" "" (500, 20) (360, 28) 12 true Theme.accent
    scoreLabel.TextAlign <- ContentAlignment.TopRight
    let topicLabel = makeLabel "topicLabel" "" (40, 52) (820, 24) 10 false Theme.muted
    let progressBar = new ProgressBar()
    progressBar.Name <- "progressBar"
    progressBar.Location <- Point(40, 82)
    progressBar.Size <- Size(820, 12)
    progressBar.Maximum <- totalQuestions
    let questionLabel = makeLabel "questionLabel" "" (40, 110) (820, 72) 15 true Theme.text

    // Four option buttons, stored in a Map: key = option position (0 = A).
    let optionCount = 4

    let optionButtons: Map<int, RadioButton> =
        Map.empty
            .Add(0, makeOptionButton 0)
            .Add(1, makeOptionButton 1)
            .Add(2, makeOptionButton 2)
            .Add(3, makeOptionButton 3)

    let answerHint =
        makeLabel "answerHintLabel" "Type your answer below, then press Enter or Submit Answer:" (70, 196) (760, 26) 10 false Theme.muted

    let answerBox = new TextBox()
    answerBox.Name <- "answerTextBox"
    answerBox.Location <- Point(70, 228)
    answerBox.Size <- Size(500, 36)
    answerBox.Font <- Theme.font 14 false
    let feedbackLabel = makeLabel "feedbackLabel" "" (40, 400) (820, 56) 12 true Theme.text
    let skipButton = makeButton "skipButton" "Skip" (420, 480) (140, 46) false
    let submitButton = makeButton "submitButton" "Submit Answer" (580, 480) (280, 46) true
    let nextButton = makeButton "nextButton" "Next Question  ▶" (580, 480) (280, 46) true

    quizPanel.Controls.Add(progressLabel)
    quizPanel.Controls.Add(scoreLabel)
    quizPanel.Controls.Add(topicLabel)
    quizPanel.Controls.Add(progressBar)
    quizPanel.Controls.Add(questionLabel)
    quizPanel.Controls.Add(answerHint)
    quizPanel.Controls.Add(answerBox)
    quizPanel.Controls.Add(feedbackLabel)
    quizPanel.Controls.Add(skipButton)
    quizPanel.Controls.Add(submitButton)
    quizPanel.Controls.Add(nextButton)

    for index in 0 .. optionCount - 1 do
        let button = optionButtons.[index]
        quizPanel.Controls.Add(button)

    // ---------- results screen ----------
    let resultsPanel = makePanel "resultsPanel"
    let resultTitle = makeLabel "resultTitleLabel" "" (40, 14) (820, 36) 18 true Theme.header
    let resultScore = makeLabel "resultScoreLabel" "" (40, 52) (820, 46) 24 true Theme.accent
    let resultGrade = makeLabel "resultGradeLabel" "" (40, 100) (820, 26) 12 true Theme.correct
    let resultMessage = makeLabel "resultMessageLabel" "" (40, 128) (820, 24) 11 false Theme.text
    let topicsLabel = makeLabel "topicsLabel" "" (40, 154) (820, 24) 10 false Theme.muted

    let grid = new DataGridView()
    grid.Name <- "resultsGrid"
    grid.Location <- Point(40, 184)
    grid.Size <- Size(820, 290)
    grid.ReadOnly <- true
    grid.AllowUserToAddRows <- false
    grid.AllowUserToDeleteRows <- false
    grid.RowHeadersVisible <- false
    grid.SelectionMode <- DataGridViewSelectionMode.FullRowSelect
    grid.AutoSizeRowsMode <- DataGridViewAutoSizeRowsMode.AllCells
    grid.BackgroundColor <- Theme.card
    grid.EnableHeadersVisualStyles <- false
    grid.ColumnHeadersDefaultCellStyle.BackColor <- Theme.header
    grid.ColumnHeadersDefaultCellStyle.ForeColor <- Color.White
    grid.ColumnHeadersDefaultCellStyle.Font <- Theme.font 10 true
    grid.DefaultCellStyle.Font <- Theme.font 10 false
    grid.DefaultCellStyle.ForeColor <- Theme.text
    grid.DefaultCellStyle.SelectionForeColor <- Theme.text
    grid.DefaultCellStyle.WrapMode <- DataGridViewTriState.True

    // The table columns: (name, header, width) tuples in a list.
    for (name, title, width) in
        [ ("number", "#", 34)
          ("question", "Question", 248)
          ("kind", "Type", 104)
          ("yourAnswer", "Your answer", 140)
          ("correctAnswer", "Correct answer", 140)
          ("result", "Result", 70)
          ("points", "Points", 50) ] do
        grid.Columns.Add(name, title) |> ignore
        grid.Columns.[name].Width <- width

    let retakeButton = makeButton "retakeButton" "Retake Quiz" (40, 490) (180, 46) true
    let newPlayerButton = makeButton "newPlayerButton" "New Player" (236, 490) (180, 46) false
    let exitButton = makeButton "exitButton" "Exit" (680, 490) (180, 46) false

    resultsPanel.Controls.Add(resultTitle)
    resultsPanel.Controls.Add(resultScore)
    resultsPanel.Controls.Add(resultGrade)
    resultsPanel.Controls.Add(resultMessage)
    resultsPanel.Controls.Add(topicsLabel)
    resultsPanel.Controls.Add(grid)
    resultsPanel.Controls.Add(retakeButton)
    resultsPanel.Controls.Add(newPlayerButton)
    resultsPanel.Controls.Add(exitButton)

    // ---------- functions that update the screens ----------

    let showScreen (screen: Panel) =
        welcomePanel.Visible <- (screen = welcomePanel)
        quizPanel.Visible <- (screen = quizPanel)
        resultsPanel.Visible <- (screen = resultsPanel)

    // Reads the answer from the window. None = nothing chosen or typed yet.
    let readAnswer () =
        match QuizFlow.currentQuestion quizState with
        | None -> None
        | Some question ->
            if isWritten question then
                if answerBox.Text.Trim() = "" then
                    None
                else
                    Some(TypedText answerBox.Text)
            else
                let mutable chosen = None

                for index in 0 .. optionCount - 1 do
                    let button = optionButtons.[index]
                    if button.Visible && button.Checked then
                        chosen <- Some(SelectedOption index)

                chosen

    let updateSubmitButton () =
        submitButton.Enabled <- (readAnswer () <> None)

    let showQuestion () =
        match QuizFlow.currentQuestion quizState with
        | None -> ()
        | Some question ->
            progressLabel.Text <- "Question " + question.Id.ToString() + " of " + totalQuestions.ToString()
            scoreLabel.Text <- "Score: " + quizState.Score.ToString() + " / " + maxPoints.ToString()

            topicLabel.Text <-
                question.Topic + "   •   " + Results.kindName question + "   •   " + Results.pointsText question.Points

            progressBar.Value <- quizState.CurrentNumber - 1
            questionLabel.Text <- question.Text
            feedbackLabel.Text <- ""

            // Clear the options of the previous question.
            for index in 0 .. optionCount - 1 do
                let button = optionButtons.[index]
                button.Checked <- false
                button.AutoCheck <- true
                button.Visible <- false
                button.ForeColor <- Theme.text
                button.Font <- Theme.font 12 false

            answerBox.Text <- ""
            answerBox.ReadOnly <- false
            answerBox.BackColor <- Color.White

            match question.Kind with
            | MultipleChoice options ->
                for index in 0 .. optionCount - 1 do
                    let button = optionButtons.[index]
                    if index < count options then
                        button.Text <- Results.describeOption options index
                        button.Visible <- true

                answerHint.Visible <- false
                answerBox.Visible <- false
            | Written ->
                answerHint.Visible <- true
                answerBox.Visible <- true
                answerBox.Focus() |> ignore

            skipButton.Visible <- true
            submitButton.Visible <- true
            nextButton.Visible <- false
            updateSubmitButton ()
            form.AcceptButton <- submitButton

    let showFeedback (record: AnswerRecord) =
        let outcome = Results.outcomeOf record
        scoreLabel.Text <- "Score: " + quizState.Score.ToString() + " / " + maxPoints.ToString()
        progressBar.Value <- quizState.CurrentNumber - 1
        feedbackLabel.Text <- Results.feedbackFor record
        feedbackLabel.ForeColor <- Theme.textColor outcome

        // Show the right option in green and a wrong choice in red.
        for index in 0 .. optionCount - 1 do
            let button = optionButtons.[index]
            button.AutoCheck <- false

            match tryGetCorrectAnswer record.Question.Id with
            | Some(CorrectOption right) ->
                if index = right then
                    button.ForeColor <- Theme.correct
                    button.Font <- Theme.font 12 true
                elif record.Given = SelectedOption index then
                    button.ForeColor <- Theme.wrong
            | _ -> ()

        if isWritten record.Question then
            answerBox.ReadOnly <- true
            answerBox.BackColor <- Theme.rowColor outcome

        skipButton.Visible <- false
        submitButton.Visible <- false
        nextButton.Text <- if QuizFlow.isFinished quizState then "See Results  ▶" else "Next Question  ▶"
        nextButton.Visible <- true
        form.AcceptButton <- nextButton
        nextButton.Focus() |> ignore

    let showResults () =
        let result = QuizFlow.finish quizState
        resultTitle.Text <- "Quiz complete, " + playerName + "!"
        resultScore.Text <- Results.scoreSummary result

        resultGrade.Text <-
            "Grade " + Results.gradeLabel result.Grade + "   •   " + Results.verdict result + "   •   "
            + result.CorrectCount.ToString() + " of " + result.TotalQuestions.ToString() + " answers correct"

        resultGrade.ForeColor <- if result.Passed then Theme.correct else Theme.wrong
        resultMessage.Text <- Results.gradeMessage result.Grade
        topicsLabel.Text <- Results.topicSummary result
        grid.Rows.Clear()

        for row in Results.resultRows result do
            let index =
                grid.Rows.Add(
                    row.Number.ToString(),
                    row.QuestionText,
                    row.Kind,
                    row.YourAnswer,
                    row.CorrectAnswer,
                    Results.outcomeText row.Outcome,
                    row.Points
                )

            grid.Rows.[index].DefaultCellStyle.BackColor <- Theme.rowColor row.Outcome
            grid.Rows.[index].DefaultCellStyle.SelectionBackColor <- Theme.rowColor row.Outcome

        grid.ClearSelection()
        showScreen resultsPanel
        form.AcceptButton <- retakeButton

    let startQuiz () =
        playerName <- if nameBox.Text.Trim() = "" then "Guest" else nameBox.Text.Trim()
        quizState <- QuizFlow.startQuiz ()
        showScreen quizPanel
        showQuestion ()

    let submit (answer: Answer) =
        quizState <- QuizFlow.submitAnswer answer quizState

        match QuizFlow.lastAnswer quizState with
        | Some record -> showFeedback record
        | None -> ()

    let next () =
        if QuizFlow.isFinished quizState then showResults () else showQuestion ()

    let showWelcome () =
        nameBox.Text <- ""
        showScreen welcomePanel
        form.AcceptButton <- startButton
        nameBox.Focus() |> ignore

    // ---------- events: what happens when the user clicks or types ----------
    startButton.Click.Add(fun _ -> startQuiz ())

    submitButton.Click.Add(fun _ ->
        match readAnswer () with
        | Some answer -> submit answer
        | None -> ())

    skipButton.Click.Add(fun _ -> submit Skipped)
    nextButton.Click.Add(fun _ -> next ())
    retakeButton.Click.Add(fun _ -> startQuiz ())
    newPlayerButton.Click.Add(fun _ -> showWelcome ())
    exitButton.Click.Add(fun _ -> form.Close())
    answerBox.TextChanged.Add(fun _ -> updateSubmitButton ())

    for index in 0 .. optionCount - 1 do
        let button = optionButtons.[index]
        button.CheckedChanged.Add(fun _ -> updateSubmitButton ())

    form.Controls.Add(header)
    form.Controls.Add(welcomePanel)
    form.Controls.Add(quizPanel)
    form.Controls.Add(resultsPanel)

    // Sizes above are for a normal screen (96 DPI); Windows scales them on bigger screens.
    form.AutoScaleDimensions <- SizeF(96.0f, 96.0f)
    form.AutoScaleMode <- AutoScaleMode.Dpi

    showWelcome ()

    { Form = form
      WelcomePanel = welcomePanel
      QuizPanel = quizPanel
      ResultsPanel = resultsPanel
      NameBox = nameBox
      StartButton = startButton
      ProgressLabel = progressLabel
      ScoreLabel = scoreLabel
      QuestionLabel = questionLabel
      OptionButtons = optionButtons
      AnswerBox = answerBox
      FeedbackLabel = feedbackLabel
      SkipButton = skipButton
      SubmitButton = submitButton
      NextButton = nextButton
      ResultTitle = resultTitle
      ResultScore = resultScore
      ResultGrade = resultGrade
      TopicsLabel = topicsLabel
      Grid = grid
      RetakeButton = retakeButton
      NewPlayerButton = newPlayerButton
      ExitButton = exitButton }
