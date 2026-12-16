module LinuxQuizWindow

open Avalonia
open Avalonia.Controls
open Avalonia.Controls.ApplicationLifetimes
open Avalonia.Controls.Primitives
open Avalonia.Layout
open Avalonia.Media
open Avalonia.Themes.Fluent
open Domain
open QuestionBank

let private add (panel: Panel) (control: Control) = panel.Children.Add(control) |> ignore

let private label text size weight =
    let control = TextBlock(Text = text, FontSize = size, Foreground = Brushes.White)
    control.FontWeight <- weight
    control.TextWrapping <- TextWrapping.Wrap
    control

let private button text primary =
    let control = Button(Content = text, Padding = Thickness(18.0, 10.0), HorizontalAlignment = HorizontalAlignment.Left)
    control.Background <- if primary then Brushes.DodgerBlue else Brushes.White
    control.Foreground <- if primary then Brushes.White else Brushes.MidnightBlue
    control

type QuizApplication() as app =
    inherit Application()

    override _.Initialize() =
        app.Styles.Add(FluentTheme())

    override _.OnFrameworkInitializationCompleted() =
        match app.ApplicationLifetime with
        | :? IClassicDesktopStyleApplicationLifetime as lifetime ->
            let window = Window(Title = "F# Quiz Application", Width = 900.0, Height = 650.0, MinWidth = 650.0, MinHeight = 500.0)
            let root = StackPanel(Margin = Thickness(36.0), Spacing = 14.0)
            window.Content <- ScrollViewer(Content = root, VerticalScrollBarVisibility = ScrollBarVisibility.Auto)

            let mutable state = QuizFlow.startQuiz ()
            let mutable playerName = "Guest"

            let reset () = root.Children.Clear()

            let rec showWelcome () =
                reset ()
                add root (label "F# Quiz Application" 28.0 FontWeight.Bold)
                add root (label ("Welcome! " + totalQuestions.ToString() + " questions, " + Results.pointsText (Scoring.maxScore questionList) + " in total.") 16.0 FontWeight.Normal)
                add root (label "Your name" 14.0 FontWeight.SemiBold)
                let nameBox = TextBox(Text = playerName, Width = 360.0, PlaceholderText = "Guest")
                add root nameBox
                let startButton = button "Start Quiz" true
                startButton.Click.Add(fun _ ->
                    playerName <- if System.String.IsNullOrWhiteSpace(nameBox.Text) then "Guest" else nameBox.Text.Trim()
                    state <- QuizFlow.startQuiz ()
                    showQuestion ())
                add root startButton

            and showQuestion () =
                reset ()

                match QuizFlow.currentQuestion state with
                | None -> showResults ()
                | Some question ->
                    add root (label ("Question " + question.Id.ToString() + " of " + totalQuestions.ToString()) 16.0 FontWeight.SemiBold)
                    add root (label ("Score: " + state.Score.ToString() + " / " + (Scoring.maxScore questionList).ToString()) 16.0 FontWeight.SemiBold)
                    add root (label (question.Topic + "  •  " + Results.pointsText question.Points) 14.0 FontWeight.Normal)
                    add root (label question.Text 21.0 FontWeight.Bold)

                    let submitButton = button "Submit Answer" true
                    submitButton.IsEnabled <- false
                    let skipButton = button "Skip" false

                    let submit answer =
                        state <- QuizFlow.submitAnswer answer state
                        showFeedback ()

                    match question.Kind with
                    | MultipleChoice options ->
                        let mutable selected = None

                        options
                        |> List.iteri (fun index optionText ->
                            let choice = RadioButton(Content = Results.describeOption options index, GroupName = "answers", FontSize = 16.0)
                            choice.PropertyChanged.Add(fun eventArgs ->
                                if eventArgs.Property = ToggleButton.IsCheckedProperty && choice.IsChecked = System.Nullable true then
                                    selected <- Some(SelectedOption index)
                                    submitButton.IsEnabled <- true)
                            add root choice)

                        submitButton.Click.Add(fun _ -> selected |> Option.iter submit)
                    | Written ->
                        let answerBox = TextBox(FontSize = 16.0, PlaceholderText = "Type your answer", Width = 520.0)
                        answerBox.TextChanged.Add(fun _ -> submitButton.IsEnabled <- not (System.String.IsNullOrWhiteSpace(answerBox.Text)))
                        submitButton.Click.Add(fun _ -> submit (TypedText answerBox.Text))
                        add root answerBox

                    skipButton.Click.Add(fun _ -> submit Skipped)
                    add root skipButton
                    add root submitButton

            and showFeedback () =
                reset ()

                match QuizFlow.lastAnswer state with
                | Some record ->
                    let outcome = if record.IsCorrect then "Correct!" elif record.Given = Skipped then "Skipped" else "Not quite"
                    add root (label outcome 28.0 FontWeight.Bold)
                    add root (label (Results.feedbackFor record) 18.0 FontWeight.Normal)
                    add root (label ("Score: " + state.Score.ToString() + " / " + (Scoring.maxScore questionList).ToString()) 16.0 FontWeight.SemiBold)
                    let nextText = if QuizFlow.isFinished state then "See Results" else "Next Question"
                    let nextButton = button nextText true
                    nextButton.Click.Add(fun _ -> if QuizFlow.isFinished state then showResults () else showQuestion ())
                    add root nextButton
                | None -> showQuestion ()

            and showResults () =
                reset ()
                let result = QuizFlow.finish state
                add root (label ("Quiz complete, " + playerName + "!") 28.0 FontWeight.Bold)
                add root (label (Results.scoreSummary result) 24.0 FontWeight.Bold)
                add root (label ("Grade " + Results.gradeLabel result.Grade + " — " + Results.verdict result) 18.0 FontWeight.SemiBold)
                add root (label (Results.gradeMessage result.Grade) 16.0 FontWeight.Normal)
                add root (label (Results.topicSummary result) 14.0 FontWeight.Normal)
                add root (label "Answer review" 18.0 FontWeight.Bold)

                Results.resultRows result
                |> List.iter (fun row -> add root (label (row.Number.ToString() + ". " + Results.outcomeText row.Outcome + " — " + row.YourAnswer + " (correct: " + row.CorrectAnswer + ")") 13.0 FontWeight.Normal))

                let retakeButton = button "Retake Quiz" true
                retakeButton.Click.Add(fun _ ->
                    state <- QuizFlow.startQuiz ()
                    showQuestion ())
                let newPlayerButton = button "New Player" false
                newPlayerButton.Click.Add(fun _ ->
                    playerName <- "Guest"
                    showWelcome ())
                add root retakeButton
                add root newPlayerButton

            showWelcome ()
            lifetime.MainWindow <- window
        | _ -> ()

        base.OnFrameworkInitializationCompleted()

let run argv =
    AppBuilder.Configure<QuizApplication>().UsePlatformDetect().StartWithClassicDesktopLifetime(argv)
