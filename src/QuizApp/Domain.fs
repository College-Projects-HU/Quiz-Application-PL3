module Domain

// The data types used in the quiz application.

// A question is either multiple-choice (with a list of options) or written.
type QuestionKind =
    | MultipleChoice of string list
    | Written

// One quiz question (Record).
type Question =
    { Id: int
      Topic: string
      Text: string
      Kind: QuestionKind
      Points: int }

// How a correct answer is stored in the answer key.
type CorrectAnswer =
    | CorrectOption of int // position of the right option: 0 = A, 1 = B, ...
    | AcceptedAnswers of string list // written answers that count as correct

// What the user gave as an answer.
type Answer =
    | SelectedOption of int
    | TypedText of string
    | Skipped

// One answered question, after it was checked.
type AnswerRecord =
    { Question: Question
      Given: Answer
      IsCorrect: bool
      PointsEarned: int }

// The state of a running quiz. It is never changed: every answer creates a new state.
type QuizState =
    { CurrentNumber: int // number of the question being asked: 1, 2, 3, ...
      Answers: Map<int, AnswerRecord> // key = question number
      Score: int }

type Grade =
    | A
    | B
    | C
    | D
    | F

// Everything shown on the results screen.
type QuizResult =
    { Records: AnswerRecord list
      TotalQuestions: int
      CorrectCount: int
      Score: int
      MaxScore: int
      Percentage: float
      Grade: Grade
      Passed: bool }
