module QuizFlow

open Domain
open QuestionBank

// TODO: implement QuizFlow
// - startQuiz: unit -> QuizState
// - currentQuestion: QuizState -> Question option
// - isFinished: QuizState -> bool
// - submitAnswer: Answer -> QuizState -> QuizState
// - lastAnswer: QuizState -> AnswerRecord option
// - recordFor: QuizState -> Question -> AnswerRecord
// - finish: QuizState -> QuizResult
// - runQuiz: (Question -> Answer) -> QuizResult
