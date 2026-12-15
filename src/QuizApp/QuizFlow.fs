module QuizFlow

open Domain
open QuestionBank

// ------------------------------------------------------------
// Running the quiz (Section 2: immutable values, Section 3: Maps, Section 6: fold and |>)
// ------------------------------------------------------------

let startQuiz () =
    { CurrentNumber = 1
      Answers = Map.empty
      Score = 0 }

let currentQuestion (state: QuizState) = tryGetQuestion state.CurrentNumber

let isFinished (state: QuizState) = state.CurrentNumber > totalQuestions

// Checks the answer of the current question and returns a NEW state.
// The old state is not changed (immutable data); the score is tracked in every new state.
let submitAnswer (answer: Answer) (state: QuizState) =
    match currentQuestion state with
    | None -> state
    | Some question ->
        let record = AnswerChecker.gradeAnswer question answer

        { CurrentNumber = state.CurrentNumber + 1
          Answers = state.Answers.Add(question.Id, record)
          Score = state.Score + record.PointsEarned }

// The answer that was just given (None before the first answer).
let lastAnswer (state: QuizState) =
    let number = state.CurrentNumber - 1

    if state.Answers.ContainsKey(number) then
        Some state.Answers.[number]
    else
        None

// The record of one question: the given answer, or "skipped" when there is none.
let recordFor (state: QuizState) (question: Question) =
    if state.Answers.ContainsKey(question.Id) then
        state.Answers.[question.Id]
    else
        { Question = question
          Given = Skipped
          IsCorrect = false
          PointsEarned = 0 }

// Builds the final result of the quiz.
let finish (state: QuizState) =
    // Partial application (Section 3): recordFor state is a function that waits for a question.
    let records = List.map (recordFor state) questionList
    let score = Scoring.calculateScore records
    let maximum = Scoring.maxScore questionList
    let percent = Scoring.percentage score maximum

    let result: QuizResult =
        { Records = records
          TotalQuestions = count records
          CorrectCount = Scoring.countCorrect records
          Score = score
          MaxScore = maximum
          Percentage = percent
          Grade = Scoring.gradeOf percent
          Passed = percent >= Scoring.passMark }

    result

// Runs a whole quiz without the window (used by the tests).
// answerFor is a function that gives the answer for each question.
let runQuiz answerFor =
    questionList
    |> List.fold (fun state question -> submitAnswer (answerFor question) state) (startQuiz ())
    |> finish
