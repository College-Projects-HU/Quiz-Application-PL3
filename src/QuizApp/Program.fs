module Program

open System
#if WINDOWS_FORMS
open System.Windows.Forms
#endif

// Starts the native UI for the current operating system.
[<EntryPoint; STAThread>]
let main argv =
#if WINDOWS_FORMS
    Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
    Application.EnableVisualStyles()

    if QuestionBank.problems = [] then
        let window = QuizForm.createQuizWindow ()
        Application.Run(window.Form)
        0
    else
        let message = List.fold (fun text problem -> text + problem + "\n") "" QuestionBank.problems
        MessageBox.Show(message, "Question bank error") |> ignore
        1
#else
    if QuestionBank.problems = [] then
        LinuxQuizWindow.run argv
    else
        Console.Error.WriteLine("Question bank error:")
        QuestionBank.problems |> List.iter (fun problem -> Console.Error.WriteLine("- " + problem))
        1
#endif
