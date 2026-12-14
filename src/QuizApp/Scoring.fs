module Scoring

open Domain

let sumWith getValue (records: AnswerRecord list) =
    List.fold (fun total record -> total + getValue record) 0 records

let calculateScore records =
    sumWith (fun (record: AnswerRecord) -> record.PointsEarned) records

let countCorrect records =
    sumWith (fun (record: AnswerRecord) -> if record.IsCorrect then 1 else 0) records

let maxScore (questions: Question list) =
    List.fold (fun total (question: Question) -> total + question.Points) 0 questions

let percentage (score: int) (maximum: int) =
    if maximum <= 0 then 0.0 else float score * 100.0 / float maximum

let passMark = 50.0

let gradeOf (percent: float) =
    if percent >= 85.0 then A
    elif percent >= 75.0 then B
    elif percent >= 65.0 then C
    elif percent >= passMark then D
    else F
