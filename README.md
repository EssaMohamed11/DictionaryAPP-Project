# Digital Dictionary

A Windows Forms desktop dictionary built with F# and .NET 8. The project is designed to demonstrate functional programming concepts alongside a graphical user interface. Dictionary entries map words to definitions and are stored in an immutable F# map.

## Features

- Add, update, delete, and search dictionary entries.
- Load the default `dictionary.json` data at startup and choose JSON files to load or save.
- Restore the built-in sample dictionary.
- Use typed results (`Result<_, string>`) to report operation errors.

## Requirements

- .NET 8 SDK
- Windows, because the graphical interface uses Windows Forms

## Build and run

From the directory containing `DictionaryApp.fsproj`, run:

```powershell
dotnet build
dotnet run
```

Keep `dictionary.json` next to the project file when running so the app can find its default data file. The application can also load and save JSON files through its file dialogs.

## Team members

| Member | Name | University ID |
| --- | --- | --- |
| 1 | عيسى محمد مصطفى سعيد | 212401203 |
| 2 | عبدالرحمن صلاح احمد سلامه | 212400573 |
| 3 | محمد على احمد فتحى | 212400738 |
| 4 | كريم صبحى محمد | 212401217 |
| 5 | محمد احمد محمد محمد | 212401257 |
| 6 | محمد طارق محمد على | 212400735 |
| 7 | محمد شعبان عويس محمد | 212401278 |
