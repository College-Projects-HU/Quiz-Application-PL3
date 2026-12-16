module Main

open System

[<EntryPoint; STAThread>]
let main argv =
    QuestionBankTests.run ()
    AnswerCheckerTests.run ()
    ScoringTests.run ()
    QuizFlowTests.run ()
    QuizSimulationTests.run ()
    ResultsTests.run ()

#if WINDOWS_FORMS
    QuizFormTests.run ()
#endif

    printfn "\nPassed: %d   Failed: %d" Check.passed Check.failed

    if Check.failed = 0 then 0 else 1
