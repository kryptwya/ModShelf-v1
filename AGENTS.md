# Rules for AI assistants working on this project
- The owner is a beginner and speaks German. Explain simply. Code, comments and UI keys are English.
- Keep it lightweight: WPF, .NET 10, no new packages without a good reason, no background services.
- Logic goes into `src/ModShelf.Core`, UI into `src/ModShelf.App`.
- Every UI text goes into all files in `Lang/`.
- No buttons that do nothing, no invented apps, links, versions or checksums.
- Never run downloads automatically, never change system settings without asking, never bypass Windows security.
- Before finishing: `dotnet run --project tests/ModShelf.Tests` and build the app.
