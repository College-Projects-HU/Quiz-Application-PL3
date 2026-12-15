module Results

open Domain
open QuestionBank

// ------------------------------------------------------------
// The texts shown after each answer and on the results screen
// ------------------------------------------------------------

let letters: Map<int, string> =
    Map.empty.Add(0, "A").Add(1, "B").Add(2, "C").Add(3, "D").Add(4, "E").Add(5, "F")

// Returns the item at a position of a list.
// fold walks through the list; its accumulator is a tuple (position, found item).
let itemAt (index: int) (items: string list) =
    let (_, found) =
        List.fold
            (fun (position, found) item ->
                if position = index then
                    (position + 1, item)
                else
                    (position + 1, found))
            (0, "")
            items

    found

let describeOption (options: string list) (index: int) =
    if letters.ContainsKey(index) then
        letters.[index] + ") " + itemAt index options
    else
        "Option " + (index + 1).ToString()

let kindName (question: Question) =
    match question.Kind with
    | MultipleChoice _ -> "Multiple choice"
    | Written -> "Written"

let pointsText (points: int) =
    if points = 1 then "1 point" else points.ToString() + " points"

let describeAnswer (question: Question) (answer: Answer) =
    match question.Kind, answer with
    | MultipleChoice options, SelectedOption index -> describeOption options index
    | Written, SelectedOption index -> "Option " + (index + 1).ToString()
    | _, TypedText text -> if text.Trim() = "" then "(empty)" else text.Trim()
    | _, Skipped -> "(skipped)"

let correctAnswerText (question: Question) =
    match question.Kind, tryGetCorrectAnswer question.Id with
    | MultipleChoice options, Some(CorrectOption index) -> describeOption options index
    | _, Some(AcceptedAnswers answers) -> itemAt 0 answers // the first accepted answer
    | _ -> "(not set)"

type Outcome =
    | Right
    | Wrong
    | NotAnswered

let outcomeOf (record: AnswerRecord) =
    if record.IsCorrect then Right
    elif record.Given = Skipped then NotAnswered
    else Wrong

let outcomeText (outcome: Outcome) =
    match outcome with
    | Right -> "Correct"
    | Wrong -> "Wrong"
    | NotAnswered -> "Skipped"

let feedbackFor (record: AnswerRecord) =
    match outcomeOf record with
    | Right -> "Correct! +" + pointsText record.PointsEarned
    | Wrong -> "Wrong. The correct answer is: " + correctAnswerText record.Question
    | NotAnswered -> "Skipped. The correct answer is: " + correctAnswerText record.Question

let gradeLabel (grade: Grade) =
    match grade with
    | A -> "A"
    | B -> "B"
    | C -> "C"
    | D -> "D"
    | F -> "F"

let gradeMessage (grade: Grade) =
    match grade with
    | A -> "Excellent!"
    | B -> "Very good!"
    | C -> "Good job."
    | D -> "You passed."
    | F -> "You did not pass this time. Try again!"

let scoreSummary (result: QuizResult) =
    let percent = System.Math.Round(result.Percentage, 1)
    result.Score.ToString() + " / " + result.MaxScore.ToString() + " points (" + percent.ToString() + "%)"

let verdict (result: QuizResult) =
    if result.Passed then "PASSED" else "NOT PASSED"

// One row of the results table.
type ResultRow =
    { Number: int
      QuestionText: string
      Kind: string
      YourAnswer: string
      CorrectAnswer: string
      Outcome: Outcome
      Points: string }

// map turns every AnswerRecord into a row of the table (Section 6).
let resultRows (result: QuizResult) =
    result.Records
    |> List.map (fun record ->
        { Number = record.Question.Id
          QuestionText = record.Question.Text
          Kind = kindName record.Question
          YourAnswer = describeAnswer record.Question record.Given
          CorrectAnswer = correctAnswerText record.Question
          Outcome = outcomeOf record
          Points = record.PointsEarned.ToString() + " / " + record.Question.Points.ToString() })

// Score by topic, for example "Lists 1/2". A Set (Section 3) keeps every topic once.
let topicSummary (result: QuizResult) =
    let topics = set (List.map (fun (record: AnswerRecord) -> record.Question.Topic) result.Records)
    let mutable text = "By topic:"

    for topic in topics do
        let inTopic = List.filter (fun (record: AnswerRecord) -> record.Question.Topic = topic) result.Records
        let correct = Scoring.countCorrect inTopic
        text <- text + "   " + topic + " " + correct.ToString() + "/" + (count inTopic).ToString()

    text
