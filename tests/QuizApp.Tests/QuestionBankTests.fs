module QuestionBankTests

open Domain
open QuestionBank
open Check

let run () =
    section "Question bank"
    test "there are 10 questions" (totalQuestions = 10)
    test "6 questions are multiple-choice" (count multipleChoiceQuestions = 6)
    test "4 questions are written" (count writtenQuestions = 4)
    test "every question is stored in the Map under its Id" (List.filter (fun q -> questions.[q.Id] <> q) questionList = [])
    test "question numbers are 1 to 10 in order" (List.map (fun q -> q.Id) questionList = [ 1; 2; 3; 4; 5; 6; 7; 8; 9; 10 ])
    test "every question has a correct answer stored" (List.filter (fun q -> not (answerKey.ContainsKey(q.Id))) questionList = [])
    test "the question bank has no problems" (problems = [])
    test "multiple-choice questions are worth 1 point" (List.filter (fun q -> q.Points <> 1) multipleChoiceQuestions = [])
    test "written questions are worth 2 points" (List.filter (fun q -> q.Points <> 2) writtenQuestions = [])
    test "tryGetQuestion finds question 3" (tryGetQuestion 3 <> None)
    test "tryGetQuestion returns None for question 99" (tryGetQuestion 99 = None)
    test "tryGetCorrectAnswer of question 1 is option B" (tryGetCorrectAnswer 1 = Some(CorrectOption 1))

    let broken = { Id = 50; Topic = "Test"; Text = "No answer"; Kind = Written; Points = 2 }
    test "problemWith reports a question without an answer" (problemWith broken <> "")
