module QuizSimulationTests

open Domain
open QuestionBank
open Check

// The right answer for every question, taken from the answer key
let rightAnswer (question: Question) =
    match tryGetCorrectAnswer question.Id with
    | Some(CorrectOption index) -> SelectedOption index
    | Some(AcceptedAnswers answers) -> TypedText(Results.itemAt 0 answers)
    | None -> Skipped

// A wrong answer for every question
let wrongAnswer (question: Question) =
    match tryGetCorrectAnswer question.Id with
    | Some(CorrectOption index) -> SelectedOption(if index = 0 then 1 else 0)
    | _ -> TypedText "I do not know"