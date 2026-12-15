module QuizFlowTests

open Domain
open QuizFlow
open Check

let run () =
    section "Quiz flow"
    let start = startQuiz ()
    test "a new quiz starts at question 1 with score 0" (start.CurrentNumber = 1 && start.Score = 0)
    test "the first question is question 1" (currentQuestion start = QuestionBank.tryGetQuestion 1)
    test "a new quiz is not finished" (not (isFinished start))
    test "there is no last answer before the first answer" (lastAnswer start = None)

    let afterRight = submitAnswer (SelectedOption 1) start
    test "after an answer the next question is asked" (afterRight.CurrentNumber = 2)
    test "a right answer adds its points to the score" (afterRight.Score = 1)
    test "the old state is not changed (immutable)" (start.CurrentNumber = 1 && start.Score = 0)

    let afterWrong = submitAnswer (SelectedOption 0) afterRight
    test "a wrong answer adds no points" (afterWrong.Score = 1)

    match lastAnswer afterWrong with
    | Some record -> test "lastAnswer is the answer just given" (record.Question.Id = 2 && not record.IsCorrect)
    | None -> test "lastAnswer is the answer just given" false

    let afterSkip = submitAnswer Skipped afterWrong
    test "a skipped question is stored as skipped" (afterSkip.Answers.[3].Given = Skipped)

    let finishedEarly = finish afterSkip
    test "finish gives a record for all 10 questions" (finishedEarly.TotalQuestions = 10)
    test "questions not reached count as skipped" (finishedEarly.Records = List.map (recordFor afterSkip) QuestionBank.questionList)
    test "finish uses the tracked score" (finishedEarly.Score = 1 && finishedEarly.CorrectCount = 1)

    // Answer every question with option 0 / empty text.
    let ended = List.fold (fun state _ -> submitAnswer (TypedText "") state) start QuestionBank.questionList
    test "after 10 answers the quiz is finished" (isFinished ended)
    test "submitting after the end changes nothing" (submitAnswer (SelectedOption 0) ended = ended)
