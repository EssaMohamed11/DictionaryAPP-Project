# Member 5 — GUI Base Layout (F# Windows Forms)

This deliverable contains `MainForm.fs` for the Digital Dictionary project.

## Add it to the team repository

The project file should compile files in this order:

1. `DictionaryCore.fs`
2. `MainForm.fs`
3. `Program.fs`

Copy `MainForm.fs` into the repository root, replacing the placeholder if one exists. The implementation expects the `DictionaryCore` module to expose `Dictionary`, `sampleDictionary`, and `defaultFilePath`, as specified in the task brief.

## Git commands

```bash
git clone https://github.com/EssaMohamed11/DictionaryAPP-Project.git
cd DictionaryAPP-Project
git pull origin main
git checkout -b feat/gui-base-grid
# Copy MainForm.fs into this folder
dotnet build
git add MainForm.fs
git commit -m "Build MainForm base layout, search bar, DataGridView, and status strip"
git push -u origin feat/gui-base-grid
```

Then open a Pull Request from `feat/gui-base-grid` to `main` on GitHub.

> The source project (`DictionaryCore.fs` and `DictionaryApp.fsproj`) was not included with the task brief, so a full project build could not be verified here. Build it in the team repository after copying the file.

## Oral-exam notes

- `inherit Form()` makes `MainForm` a Windows Forms window, so it receives the standard form properties and behavior.
- `Dock` controls how a control attaches to its parent. `Top` and `Bottom` reserve those edges; `Fill` uses the remaining space.
- `DataGridView` displays tabular data. Here it has two columns and is read-only so users can select and view dictionary entries without editing cells directly.
