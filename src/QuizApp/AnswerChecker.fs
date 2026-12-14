module AnswerChecker

open Domain
open QuestionBank

// ------------------------------------------------------------
// Comparing the user's answer with the stored correct answer (Section 2: Pattern Matching)
// ------------------------------------------------------------

// Function composition (Section 5): first trim the spaces, then make the text upper case,
// so "  Mutable " and "mutable" are the same answer.
let trimText (text: string) = text.Trim()
let toUpperCase (text: string) = text.ToUpper()
let cleanText = trimText >> toUpperCase

let isCorrect (correct: CorrectAnswer) (given: Answer) =
    match correct, given with
    | CorrectOption expected, SelectedOption chosen -> chosen = expected
    | AcceptedAnswers accepted, TypedText typed ->
        let typed = cleanText typed
        let matching = List.filter (fun answer -> cleanText answer = typed) accepted
        typed <> "" && count matching > 0
    | _ -> false // skipped, or an answer of the wrong kind

// Checks one answer and returns a new AnswerRecord with the points earned.
let gradeAnswer (question: Question) (given: Answer) =
    let correct =
        match tryGetCorrectAnswer question.Id with
        | Some correctAnswer -> isCorrect correctAnswer given
        | None -> false

    { Question = question
      Given = given
      IsCorrect = correct
      PointsEarned = if correct then question.Points else 0 }