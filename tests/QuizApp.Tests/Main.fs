module Main

open System

[<EntryPoint; STAThread>]
let main argv =
    // TODO: call each test suite's run () in order:
    // QuestionBankTests.run ()
    // AnswerCheckerTests.run ()
    // ScoringTests.run ()
    // QuizFlowTests.run ()
    // QuizSimulationTests.run ()
    // ResultsTests.run ()
    // QuizFormTests.run ()

    printfn "\nPassed: %d   Failed: %d" Check.passed Check.failed

    if Check.failed = 0 then 0 else 1
