module QuizFormTests

open Domain
open Check

// These tests open the real window and click its buttons.
let run () =
    section "Window (Windows Forms)"
    let window = QuizForm.createQuizWindow ()
    window.Form.Show()

    test "the window opens on the welcome screen" (window.WelcomePanel.Visible && not window.QuizPanel.Visible)

    window.NameBox.Text <- "Sara"
    window.StartButton.PerformClick()
    test "Start shows the question screen" (window.QuizPanel.Visible && not window.WelcomePanel.Visible)
    test "the first question is shown" (window.QuestionLabel.Text = QuestionBank.questions.[1].Text)
    test "progress shows Question 1 of 10" (window.ProgressLabel.Text = "Question 1 of 10")
    test "four options are shown for question 1" (window.OptionButtons.[3].Visible && window.OptionButtons.[0].Text = "A) var")
    test "Submit is disabled before an answer is chosen" (not window.SubmitButton.Enabled)

    // Question 1: choose B (right)
    window.OptionButtons.[1].Checked <- true
    test "Submit is enabled after choosing an option" window.SubmitButton.Enabled
    window.SubmitButton.PerformClick()
    test "feedback says Correct" (window.FeedbackLabel.Text = "Correct! +1 point")
    test "the score is updated" (window.ScoreLabel.Text = "Score: 1 / 14")
    test "Next is shown after answering" (window.NextButton.Visible && not window.SubmitButton.Visible)
    window.NextButton.PerformClick()

    // Question 2: choose A (wrong)
    window.OptionButtons.[0].Checked <- true
    window.SubmitButton.PerformClick()
    test "feedback for a wrong answer shows the correct one" (window.FeedbackLabel.Text = "Wrong. The correct answer is: B) Immutable (it cannot be changed)")
    window.NextButton.PerformClick()

    // Question 3: skip
    window.SkipButton.PerformClick()
    test "feedback for a skipped question" (window.FeedbackLabel.Text = "Skipped. The correct answer is: A) [2; 4; 6]")
    window.NextButton.PerformClick()

    // Questions 4 to 6: right options
    for answer in [ 2; 3; 0 ] do
        window.OptionButtons.[answer].Checked <- true
        window.SubmitButton.PerformClick()
        window.NextButton.PerformClick()

    // Question 7 is written
    test "a written question shows the answer box" (window.AnswerBox.Visible && not window.OptionButtons.[0].Visible)
    window.AnswerBox.Text <- "  MUTABLE "
    window.SubmitButton.PerformClick()
    test "a written answer is checked without caring about capitals" (window.FeedbackLabel.Text = "Correct! +2 points")
    window.NextButton.PerformClick()

    // Questions 8 to 10
    for answer in [ "ten"; "match"; "WinForms" ] do
        window.AnswerBox.Text <- answer
        window.SubmitButton.PerformClick()

        if window.NextButton.Text = "See Results  ▶" then
            test "the last question offers See Results" (QuizForm.quizState.CurrentNumber = 11)

        window.NextButton.PerformClick()

    test "the results screen is shown" (window.ResultsPanel.Visible && not window.QuizPanel.Visible)
    test "results greet the player" (window.ResultTitle.Text = "Quiz complete, Sara!")
    test "results show the score" (window.ResultScore.Text = "12 / 14 points (85.7%)")
    test "results show the grade" (window.ResultGrade.Text = "Grade A   •   PASSED   •   8 of 10 answers correct")
    test "the results table has 10 rows" (window.Grid.Rows.Count = 10)
    test "row 2 of the table is marked Wrong" (window.Grid.Rows.[1].Cells.[5].Value.ToString() = "Wrong")
    test "row 3 of the table is marked Skipped" (window.Grid.Rows.[2].Cells.[5].Value.ToString() = "Skipped")

    window.RetakeButton.PerformClick()
    test "Retake starts again at question 1 with score 0" (window.QuizPanel.Visible && window.ProgressLabel.Text = "Question 1 of 10" && QuizForm.quizState.Score = 0)

    window.SkipButton.PerformClick()
    window.NextButton.PerformClick()
    test "after a retake the quiz works again" (window.ProgressLabel.Text = "Question 2 of 10")

    window.Form.Close()
