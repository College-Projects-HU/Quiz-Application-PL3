module ConsoleQuiz

open System
open Domain
open QuestionBank

let private divider () = printfn "\n%s" (String.replicate 72 "-")

let private prompt text =
    printf "%s" text
    Console.Out.Flush()
    Console.ReadLine()

let private readName () =
    match prompt "Your name (leave blank for Guest): " with
    | null
    | "" -> "Guest"
    | name when String.IsNullOrWhiteSpace name -> "Guest"
    | name -> name.Trim()

let private readAnswer question =
    match question.Kind with
    | MultipleChoice options ->
        options
        |> List.iteri (fun index option -> printfn "  %s" (Results.describeOption options index))

        let rec choose () =
            match prompt "Choose A-D, or S to skip: " with
            | null
            | "s"
            | "S" -> Skipped
            | value ->
                let value = value.Trim().ToUpperInvariant()
                let index = if value.Length = 1 then int value.[0] - int 'A' else -1

                if index >= 0 && index < List.length options then
                    SelectedOption index
                else
                    printfn "Please enter one of A, B, C, D, or S."
                    choose ()

        choose ()
    | Written ->
        match prompt "Your answer (or S to skip): " with
        | null -> Skipped
        | answer when answer.Trim().Equals("S", StringComparison.OrdinalIgnoreCase) -> Skipped
        | answer when String.IsNullOrWhiteSpace answer -> Skipped
        | answer -> TypedText answer

let private printResults player result =
    divider ()
    printfn "Quiz complete, %s!" player
    printfn "%s" (Results.scoreSummary result)
    printfn "Grade %s - %s - %d of %d answers correct" (Results.gradeLabel result.Grade) (Results.verdict result) result.CorrectCount result.TotalQuestions
    printfn "%s" (Results.gradeMessage result.Grade)
    printfn "%s" (Results.topicSummary result)
    printfn "\nAnswer review:"

    Results.resultRows result
    |> List.iter (fun row ->
        printfn "%d. %s" row.Number row.QuestionText
        printfn "   Your answer: %s | Correct: %s | %s (%s)" row.YourAnswer row.CorrectAnswer (Results.outcomeText row.Outcome) row.Points)

let run () =
    printfn "F# Quiz Application"
    printfn "%d questions, %s total. Type S whenever you want to skip a question." totalQuestions (Results.pointsText (Scoring.maxScore questionList))
    let player = readName ()
    let mutable state = QuizFlow.startQuiz ()

    while not (QuizFlow.isFinished state) do
        match QuizFlow.currentQuestion state with
        | None -> ()
        | Some question ->
            divider ()
            printfn "Question %d of %d | %s | %s" question.Id totalQuestions question.Topic (Results.pointsText question.Points)
            printfn "%s" question.Text
            state <- QuizFlow.submitAnswer (readAnswer question) state

            match QuizFlow.lastAnswer state with
            | Some record ->
                printfn "%s" (Results.feedbackFor record)
                printfn "Score: %d / %d" state.Score (Scoring.maxScore questionList)
            | None -> ()

    printResults player (QuizFlow.finish state)
    0
