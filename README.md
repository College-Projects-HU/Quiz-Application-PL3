# F# Quiz Application (PL-3)

A cross-platform quiz application written in F# (.NET 10), structured so that 7 team members can implement and test their modules in parallel without merge conflicts or F# compile-order issues. It uses Windows Forms on Windows and a dynamic Avalonia desktop window on Linux.

## Commands

Build the solution:

```bash
dotnet build QuizApp.sln -m:1
```

Run the application:

```bash
dotnet run --project src/QuizApp
```

Run the test suite:

```bash
dotnet run --project tests/QuizApp.Tests
```

## Screenshots

| Welcome | Question |
|---|---|
| ![Welcome](screenshots/welcome.png) | ![Question](screenshots/question.png) |

| Feedback | Written question |
|---|---|
| ![Feedback](screenshots/feedback.png) | ![Written](screenshots/written.png) |

| Results |
|---|
| ![Results](screenshots/results.png) |

## Project Structure

| Path | Description |
|---|---|
| `QuizApp.sln` | Visual Studio solution with `src` and `tests` folders |
| `src/QuizApp/QuizApp.fsproj` | Platform-specific F# GUI app (`net10.0-windows` on Windows, `net10.0` on Linux) |
| `src/QuizApp/Domain.fs` | Shared domain types (`Question`, `Answer`, `QuizState`, `Grade`, `QuizResult`) |
| `src/QuizApp/QuestionBank.fs` | Question catalog, answer key, lookup helpers, and validation |
| `src/QuizApp/AnswerChecker.fs` | Text normalization and answer grading |
| `src/QuizApp/Scoring.fs` | Score aggregation, percentage, pass mark, and grade calculation |
| `src/QuizApp/QuizFlow.fs` | Quiz state transitions, submission flow, and full quiz runner |
| `src/QuizApp/Results.fs` | Result presentation types, formatting, feedback, and summaries |
| `src/QuizApp/Theme.fs` | Windows Forms color palette, fonts, and outcome styling helpers |
| `src/QuizApp/QuizForm.fs` | Windows Forms layout (`QuizWindow`) and UI event handling, built on Windows only |
| `src/QuizApp/LinuxQuizWindow.fs` | Linux Avalonia desktop window with in-place quiz updates |
| `src/QuizApp/Program.fs` | Application entry point |
| `tests/QuizApp.Tests/QuizApp.Tests.fsproj` | Lightweight console test runner (no external test packages) |
| `tests/QuizApp.Tests/Check.fs` | Minimal assertion helpers (`test`, `section`, counters) |
| `tests/QuizApp.Tests/*Tests.fs` | Module-specific test suites (the WinForms UI test runs on Windows only) |
| `tests/QuizApp.Tests/Main.fs` | Test runner entry point |
| `screenshots/` | Application screenshots |

## Team Ownership

| # | Name | GitHub | Part |
|---|---|---|---|
| 1 | Rahma Shaban | [@Rahma-Shaban](https://github.com/Rahma-Shaban) | `Domain.fs`, solution file, `README.md`, `QuizSimulationTests.fs` |
| 2 | Abdelrahman Nader | [@abdunader](https://github.com/abdunader) | `QuestionBank.fs` and `QuestionBankTests.fs` |
| 3 | Ahmed Hany | [@Ahmedhany156](https://github.com/Ahmedhany156) | `AnswerChecker.fs` and `AnswerCheckerTests.fs` |
| 4 | Kareem Ayman | [@KareemDeif](https://github.com/KareemDeif) | `Scoring.fs` and `ScoringTests.fs` |
| 5 | Ahmed Adel | [@drghamy](https://github.com/drghamy) | `QuizFlow.fs`, test project setup (`Check.fs`, `Main.fs`), and `QuizFlowTests.fs` |
| 6 | Ahmed Magdy | [@ahmed-magdy-gitt](https://github.com/ahmed-magdy-gitt) | `Results.fs` and `ResultsTests.fs` |
| 7 | Ebrahim | [@Ebrahim1001](https://github.com/Ebrahim1001) | GUI: `Theme.fs`, `QuizForm.fs`, `Program.fs`, and `QuizFormTests.fs` |
