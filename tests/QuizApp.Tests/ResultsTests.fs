module ResultsTests

open Domain
open QuestionBank
open Results
open Check

let run () =
    section "Results texts"
    let options = [ "var"; "let"; "const"; "dim" ]
    test "itemAt finds the item at a position" (itemAt 2 options = "const")
    test "itemAt returns empty text for a missing position" (itemAt 9 options = "")
    test "describeOption shows the letter and the text" (describeOption options 1 = "B) let")
    test "pointsText says 1 point" (pointsText 1 = "1 point")
    test "pointsText says 2 points" (pointsText 2 = "2 points")
    test "kindName of question 1 is Multiple choice" (kindName questions.[1] = "Multiple choice")
    test "a skipped answer is shown as (skipped)" (describeAnswer questions.[7] Skipped = "(skipped)")
    test "a typed answer is shown trimmed" (describeAnswer questions.[7] (TypedText "  mutable ") = "mutable")
    test "the correct answer of question 1 is B) let" (correctAnswerText questions.[1] = "B) let")
    test "the correct answer of question 9 is match" (correctAnswerText questions.[9] = "match")

    let right = AnswerChecker.gradeAnswer questions.[1] (SelectedOption 1)
    let wrong = AnswerChecker.gradeAnswer questions.[1] (SelectedOption 3)
    let skipped = AnswerChecker.gradeAnswer questions.[1] Skipped
    test "outcomes: right, wrong and skipped" (outcomeOf right = Right && outcomeOf wrong = Wrong && outcomeOf skipped = NotAnswered)
    test "feedback for a right answer" (feedbackFor right = "Correct! +1 point")
    test "feedback for a wrong answer shows the correct answer" (feedbackFor wrong = "Wrong. The correct answer is: B) let")

    let result = QuizFlow.runQuiz (fun _ -> Skipped)
    test "scoreSummary of 0 points" (scoreSummary result = "0 / 14 points (0%)")
    test "verdict of a failed quiz" (verdict result = "NOT PASSED")
    test "the results table has 10 rows" (count (resultRows result) = 10)
    test "the topic summary counts each topic once" (topicSummary result = "By topic:   Collections 0/1   F# Basics 0/1   Functions 0/1   GUI 0/1   Immutability 0/2   Lists 0/2   Pattern Matching 0/2")
    test "grade labels and messages" (gradeLabel A = "A" && gradeMessage F = "You did not pass this time. Try again!")
