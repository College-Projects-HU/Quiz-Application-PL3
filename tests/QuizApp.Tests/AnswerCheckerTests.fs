module AnswerCheckerTests

open Domain
open QuestionBank
open AnswerChecker
open Check

let run () =
    section "Answer checker"
    test "the right option is correct" (isCorrect (CorrectOption 2) (SelectedOption 2))
    test "a different option is wrong" (not (isCorrect (CorrectOption 2) (SelectedOption 1)))
    test "a written answer is correct" (isCorrect (AcceptedAnswers [ "mutable" ]) (TypedText "mutable"))
    test "capital letters do not matter" (isCorrect (AcceptedAnswers [ "mutable" ]) (TypedText "MUTABLE"))
    test "spaces before and after do not matter" (isCorrect (AcceptedAnswers [ "match" ]) (TypedText "   match  "))
    test "any of the accepted answers is correct" (isCorrect (AcceptedAnswers [ "10"; "ten" ]) (TypedText "Ten"))
    test "a wrong written answer is wrong" (not (isCorrect (AcceptedAnswers [ "match" ]) (TypedText "switch")))
    test "an empty written answer is wrong" (not (isCorrect (AcceptedAnswers [ "match" ]) (TypedText "   ")))
    test "a skipped question is wrong" (not (isCorrect (CorrectOption 0) Skipped))
    test "an answer of the wrong kind is wrong" (not (isCorrect (CorrectOption 0) (TypedText "A")))
    test "cleanText trims and makes upper case" (cleanText "  Windows Forms " = "WINDOWS FORMS")

    let question1 = questions.[1]
    let right = gradeAnswer question1 (SelectedOption 1)
    let wrong = gradeAnswer question1 (SelectedOption 0)
    test "gradeAnswer gives the points for a right answer" (right.IsCorrect && right.PointsEarned = 1)
    test "gradeAnswer gives 0 points for a wrong answer" (not wrong.IsCorrect && wrong.PointsEarned = 0)
    test "gradeAnswer keeps the given answer" (wrong.Given = SelectedOption 0)

    let question7 = questions.[7]
    test "a right written answer earns 2 points" ((gradeAnswer question7 (TypedText "Mutable")).PointsEarned = 2)