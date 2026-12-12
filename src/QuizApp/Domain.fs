module Domain

type QuestionKind =
    | MultipleChoice of string list
    | Written

type Question = {
    Id: int
    Topic: string
    Text: string
    Kind: QuestionKind
    Points: int
}

type CorrectAnswer =
    | CorrectOption of int
    | AcceptedAnswers of string list

type Answer =
    | SelectedOption of int
    | TypedText of string
    | Skipped

type AnswerRecord = {
    Question: Question
    Given: Answer
    IsCorrect: bool
    PointsEarned: int
}

type QuizState = {
    CurrentNumber: int
    Answers: Map<int, AnswerRecord>
    Score: int
}

type Grade =
    | A
    | B
    | C
    | D
    | F

type QuizResult = {
    Records: AnswerRecord list
    TotalQuestions: int
    CorrectCount: int
    Score: int
    MaxScore: int
    Percentage: float
    Grade: Grade
    Passed: bool
}
