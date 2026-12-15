module Program

open System
open System.Windows.Forms

// The program starts here.
[<EntryPoint; STAThread>]
let main argv =
    Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
    Application.EnableVisualStyles()

    if QuestionBank.problems = [] then
        let window = QuizForm.createQuizWindow ()
        Application.Run(window.Form)
        0
    else
        // A mistake in the question bank: show it instead of starting the quiz.
        let message = List.fold (fun text problem -> text + problem + "\n") "" QuestionBank.problems
        MessageBox.Show(message, "Question bank error") |> ignore
        1
