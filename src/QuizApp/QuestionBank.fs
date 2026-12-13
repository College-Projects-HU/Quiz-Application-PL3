module QuestionBank

open Domain

// ------------------------------------------------------------
// The questions and the correct answers (Section 3: Lists, Records and Maps)
// ------------------------------------------------------------

let multipleChoicePoints = 1
let writtenPoints = 2

// Small functions that build a question record.
let multipleChoice id topic text options =
    { Id = id
      Topic = topic
      Text = text
      Kind = MultipleChoice options
      Points = multipleChoicePoints }

let written id topic text =
    { Id = id
      Topic = topic
      Text = text
      Kind = Written
      Points = writtenPoints }

// All questions in the order they are asked (a List of Records).
// The Id of each question is also its number in the quiz: 1, 2, 3, ...
let questionList =
    [ multipleChoice 1 "F# Basics" "Which keyword is used to declare a value in F#?" [ "var"; "let"; "const"; "dim" ]
      multipleChoice
          2
          "Immutability"
          "By default, a value declared in F# is:"
          [ "Mutable (it can be changed later)"
            "Immutable (it cannot be changed)"
            "Global (visible everywhere)"
            "Always null" ]
      multipleChoice
          3
          "Lists"
          "What is the result of   [1; 2; 3] |> List.map (fun x -> x * 2)   ?"
          [ "[2; 4; 6]"; "[1; 2; 3]"; "[3; 4; 5]"; "12" ]
      multipleChoice
          4
          "Pattern Matching"
          "Which F# feature compares a value against several cases and runs the first case that matches?"
          [ "Inheritance"; "Reflection"; "Pattern matching"; "Type casting" ]
      multipleChoice 5 "Collections" "Which F# collection stores data as key/value pairs?" [ "List"; "Array"; "Set"; "Map" ]
      multipleChoice
          6
          "Functions"
          "A function that takes another function as an argument is called a:"
          [ "Higher-order function"; "Recursive function"; "Mutable function"; "Inline function" ]
      written 7 "Immutability" "Which keyword makes an F# value changeable (not immutable)?"
      written 8 "Lists" "What is the value of   List.fold (fun acc x -> acc + x) 0 [1; 2; 3; 4]   ?"
      written 9 "Pattern Matching" "Fill in the missing keyword:    ____ x with | 0 -> \"zero\" | _ -> \"other\""
      written 10 "GUI" "Which .NET library is used to build the window of this quiz application?" ]

// The same questions stored in a Map: key = question Id.
// fold starts with an empty Map and adds the questions one by one (every Add creates a new Map).
let questions: Map<int, Question> =
    List.fold (fun (bank: Map<int, Question>) question -> bank.Add(question.Id, question)) Map.empty questionList

// The correct answers, stored separately so every answer can be compared with them (Map).
let answerKey: Map<int, CorrectAnswer> =
    Map.empty
        .Add(1, CorrectOption 1)
        .Add(2, CorrectOption 1)
        .Add(3, CorrectOption 0)
        .Add(4, CorrectOption 2)
        .Add(5, CorrectOption 3)
        .Add(6, CorrectOption 0)
        .Add(7, AcceptedAnswers [ "mutable" ])
        .Add(8, AcceptedAnswers [ "10"; "ten" ])
        .Add(9, AcceptedAnswers [ "match" ])
        .Add(10, AcceptedAnswers [ "Windows Forms"; "WinForms"; "System.Windows.Forms" ])

// Counts the items of any list with fold (Section 6).
let count list = List.fold (fun total _ -> total + 1) 0 list

let totalQuestions = count questionList

// Looking up a key that may not exist returns an Option (Section 5): Some value or None.
let tryGetQuestion id =
    if questions.ContainsKey(id) then Some questions.[id] else None

let tryGetCorrectAnswer id =
    if answerKey.ContainsKey(id) then Some answerKey.[id] else None

let isMultipleChoice (question: Question) =
    match question.Kind with
    | MultipleChoice _ -> true
    | Written -> false

let isWritten (question: Question) =
    match question.Kind with
    | Written -> true
    | MultipleChoice _ -> false

// filter keeps only the questions of one kind (Section 6).
let multipleChoiceQuestions = List.filter isMultipleChoice questionList
let writtenQuestions = List.filter isWritten questionList

// Checks one question against the answer key. "" means no problem.
let problemWith (question: Question) =
    let name = "Question " + question.Id.ToString()

    match question.Kind, tryGetCorrectAnswer question.Id with
    | _, None -> name + " has no correct answer in the answer key"
    | MultipleChoice options, Some(CorrectOption index) ->
        if index < 0 || index >= count options then
            name + ": the correct option does not exist"
        else
            ""
    | Written, Some(AcceptedAnswers answers) ->
        if count answers = 0 then name + " has no accepted answers" else ""
    | _ -> name + ": the stored answer does not match the question type"

// All problems of the question bank (an empty list when everything is fine).
let problems =
    questionList
    |> List.map problemWith
    |> List.filter (fun problem -> problem <> "")
