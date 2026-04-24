# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Tech Stack

**.NET MAUI 9** cross-platform app targeting Android, iOS, macOS Catalyst, and Windows from a single project.

## Build & Run Commands

```bash
# Build (default platform)
dotnet build

# Build release
dotnet build -c Release

# Run on Windows
dotnet run -f net9.0-windows10.0.19041.0

# Run on Android (requires connected device or emulator)
dotnet build -t:Run -f net9.0-android

# Run on iOS (requires Mac)
dotnet build -t:Run -f net9.0-ios
```

All commands should be run from `Mobile_MyNotion/` (the project directory containing the `.csproj`).

## Architecture

**Application startup flow:**
1. Platform entry point (`Platforms/<platform>/`) bootstraps the MAUI host
2. `MauiProgram.cs` — composition root: registers fonts, DI services, ViewModels, and Pages
3. `App.xaml.cs` — creates the application window and loads resource dictionaries
4. `AppShell.xaml` / `AppShell.xaml.cs` — Shell navigation routes; `NoteDetailPage` is registered as a programmatic route via `Routing.RegisterRoute`
5. `Views/` — Pages with code-behind that set `BindingContext` from DI

**MVVM layers:**
- `Models/Note.cs` — plain data model (Id, Title, Content, UpdatedAt)
- `Services/NoteService.cs` — singleton; persists notes as JSON in `FileSystem.AppDataDirectory/notes.json`; maintains an in-memory cache
- `ViewModels/NotesViewModel.cs` — list of notes, commands for load/new/open/delete
- `ViewModels/NoteDetailViewModel.cs` — single note edit; implements `IQueryAttributable` for Shell query param `?id=`; auto-saves via `SaveAsync()` called from `NoteDetailPage.OnDisappearing`
- `Views/NotesPage.xaml` — `CollectionView` with swipe-to-delete + FAB; reloads list on `OnAppearing`
- `Views/NoteDetailPage.xaml` — `Entry` (title) + `Editor` (body); delete via `ToolbarItem`

**Navigation pattern:** Shell push navigation (`Shell.Current.GoToAsync`). New note → no query param, existing note → `?id={note.Id}`. Back navigation is handled by Shell (`.."`) after save/delete.

**DI registration:** `NoteService` is singleton; `NotesViewModel`, `NoteDetailViewModel`, `NotesPage`, and `NoteDetailPage` are transient (new instance per navigation).

**Platform permissions** (e.g., internet access) are declared in `Platforms/Android/AndroidManifest.xml` and `Platforms/iOS/Info.plist`.

## Project Conventions

- `ImplicitUsings` and `Nullable` are both enabled — no need for common `using` statements; use `?` and null-safety idioms throughout.
- XAML resources are merged application-wide through `App.xaml`; add new resource dictionaries there.
- Platform-agnostic assets (fonts, images, splash) live in `Resources/` and are automatically included for all targets by the single-project build system.
