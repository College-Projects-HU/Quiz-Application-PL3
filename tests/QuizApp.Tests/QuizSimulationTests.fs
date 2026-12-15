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

let run () =
    section "Whole quiz simulations"
    let perfect = QuizFlow.runQuiz rightAnswer
    test "all right: 14 / 14 points" (perfect.Score = 14 && perfect.MaxScore = 14)
    test "all right: 100% and grade A" (perfect.Percentage = 100.0 && perfect.Grade = A && perfect.Passed)

    let allWrong = QuizFlow.runQuiz wrongAnswer
    test "all wrong: 0 points, grade F, not passed" (allWrong.Score = 0 && allWrong.Grade = F && not allWrong.Passed)

    let allSkipped = QuizFlow.runQuiz (fun _ -> Skipped)
    test "all skipped: 0 correct answers" (allSkipped.CorrectCount = 0)

    // Only the multiple-choice questions right: 6 points of 14 = 42.9%
    let onlyChoices = QuizFlow.runQuiz (fun question -> if isMultipleChoice question then rightAnswer question else Skipped)
    test "only multiple-choice right: 6 points, grade F" (onlyChoices.Score = 6 && onlyChoices.Grade = F)

    // Only the written questions right: 8 points of 14 = 57.1%
    let onlyWritten = QuizFlow.runQuiz (fun question -> if isWritten question then rightAnswer question else Skipped)
    test "only written right: 8 points, grade D, passed" (onlyWritten.Score = 8 && onlyWritten.Grade = D && onlyWritten.Passed)

    // Two wrong answers (questions 1 and 2): 12 of 14 = 85.7%
    let twoWrong = QuizFlow.runQuiz (fun question -> if question.Id <= 2 then wrongAnswer question else rightAnswer question)
    test "two wrong: 12 points, 8 correct, grade A" (twoWrong.Score = 12 && twoWrong.CorrectCount = 8 && twoWrong.Grade = A)
