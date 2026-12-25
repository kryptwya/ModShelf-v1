# ModShelf
**Discover. Customize. Build.**

A lightweight Windows app to discover open-source software and customize your experience. Early development (0.1.0).

## What works
- Marketplace with a curated catalog, search, category and tag filters, details and official links
- Saved apps (Collections)
- App styles: Fluent Glass, Midnight, Minimal, Light, AMOLED, Custom; accent color, corners, size, import/export
- Shortcuts to official Windows personalization settings
- English and German

## Not built yet
Desktop theme packages, download manager, checksum verification, screenshots.

## Run
Requires Windows 10/11 and the .NET 10 SDK.

    dotnet run --project src/ModShelf.App

Tests: `dotnet run --project tests/ModShelf.Tests`

Prebuilt files: GitHub tab **Actions** → latest successful run → **ModShelf-win-x64** (needs the .NET 10 Desktop Runtime). The build is not code-signed, so Windows SmartScreen may warn.

## Privacy
No accounts, no telemetry. The app itself makes no network requests; links open in your browser after a click. Settings and a local error log are stored in `%LocalAppData%\ModShelf`.

## License
Not chosen yet, see [docs/LICENSE-CHOICE.md](docs/LICENSE-CHOICE.md). Listed software belongs to its authors and has its own licenses.
