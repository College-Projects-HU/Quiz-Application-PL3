module ScoringTests

open Domain
open QuestionBank
open Scoring
open Check

let makeRecord (question: Question) (correct: bool) =
    { Question = question
      Given = Skipped
      IsCorrect = correct
      PointsEarned = if correct then question.Points else 0 }

let run () =
    section "Scoring"
    // question 1 is worth 1 point, questions 7 and 8 are worth 2 points
    let records = [ makeRecord questions.[1] true; makeRecord questions.[7] false; makeRecord questions.[8] true ]
    test "calculateScore adds the points of the right answers" (calculateScore records = 3)
    test "countCorrect counts the right answers" (countCorrect records = 2)
    test "the score of no answers is 0" (calculateScore [] = 0)
    test "the maximum score is 14 points (6 x 1 + 4 x 2)" (maxScore questionList = 14)
    test "percentage of 7 out of 14 is 50" (percentage 7 14 = 50.0)
    test "percentage with a maximum of 0 is 0" (percentage 5 0 = 0.0)
    test "85% is grade A" (gradeOf 85.0 = A)
    test "75% is grade B" (gradeOf 75.0 = B)
    test "65% is grade C" (gradeOf 65.0 = C)
    test "50% is grade D (the pass mark)" (gradeOf 50.0 = D)
    test "49.9% is grade F" (gradeOf 49.9 = F)
