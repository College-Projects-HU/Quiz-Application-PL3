module QuizForm

open System.Drawing
open System.Windows.Forms
open Domain
open QuestionBank

type QuizWindow = {
    Form: Form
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
    ExitButton: Button
}

// TODO: implement createQuizWindow: unit -> QuizWindow
