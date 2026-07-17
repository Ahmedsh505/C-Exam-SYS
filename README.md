# 📝 Exam System

A console-based examination system in C# built as a deliberately thorough **OOP showcase**:
students authenticate, choose a practice or final exam, answer timed questions of three
different types, and get graded — with every question logged to disk.

*Built during my backend training at the Digital Egypt Pioneers Initiative (DEPI).*

## What it demonstrates

- **Inheritance & abstraction** — abstract `Question` base with `TrueFalseQuestion`, `ChooseOneQuestion`, and `ChooseAllQuestion`; abstract `Exam` specialized into `PracticeExam` (with hints) and `FinalExam` (strict, timed).
- **Polymorphism** — exams display and grade any question type through the base contract.
- **Events & delegates** — a `TestStarted` event notifies the authenticated student when an exam begins (`TestStartedEventHandler`).
- **Prototype pattern** — questions implement `Clone()` so the final exam reuses practice questions without shared state.
- **Encapsulated authentication** — a login portal with masked password input (`SecureInput.ReadPassword`).
- **File I/O** — every created question is appended to a per-run question log that the app can read back.

## Structure

```
ExamSystem.sln
└── Exam_Sys/
    ├── Program.cs        Entry point — builds subjects, exams, questions; auth portal
    ├── Answers/          Answer + AnswerList
    ├── Exam/             Exam (abstract) → PracticeExam, FinalExam
    ├── Questions/        Question (abstract) → TrueFalse / ChooseOne / ChooseAll + QuestionList (logging)
    ├── Security/         SecureInput — masked console password reading
    ├── Student/          Student — credentials, event handler
    └── Subject/          Subject — course metadata
```

## Run it

```powershell
dotnet run --project Exam_Sys
```

Requires the .NET 8 SDK (retargeted from .NET 5).

**Demo logins** (fake accounts baked into `Program.cs`):

| Username | Password | Student |
|---|---|---|
| `sarah.j` | `demo123` | Sarah Johnson |
| `mike.c` | `demo456` | Michael Chen |
| `emma.r` | `demo789` | Emma Rodriguez |
| `ahmed.s` | `demo2026` | Ahmed Sherif |

After logging in, pick `[1]` Practice Test (15 min) or `[2]` Final Exam (120 min), answer the
questions, and the app prints your result plus a preview of the question log.
