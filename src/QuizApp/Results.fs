module Results

open Domain
open QuestionBank

type Outcome =
    | Right
    | Wrong
    | NotAnswered

type ResultRow = {
    Number: int
    QuestionText: string
    Kind: string
    YourAnswer: string
    CorrectAnswer: string
    Outcome: Outcome
    Points: string
}

// TODO: implement Results
// - letters
// - itemAt
// - describeOption
// - kindName
// - pointsText
// - describeAnswer
// - correctAnswerText
// - outcomeOf
// - outcomeText
// - feedbackFor
// - gradeLabel
// - gradeMessage
// - scoreSummary
// - verdict
// - resultRows
// - topicSummary
