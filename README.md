# C# Console Projects

Two small console programs written in C# for a university *Structured Programming* course:
a Snake game and a GPA calculator. They stick to the basics from the course: **loops, arrays and methods**.
GradeBook also uses simple `List<>` collections. Both target .NET 10.

| Program | What it is | Controls | Code explained |
|---------|-----------|----------|----------------|
| [Snake](Games/Snake) | Eat food, grow, don't hit the wall or yourself. It speeds up as you score. | Arrow keys or WASD, `Esc` quits | [PDF](docs/Snake-explained.pdf) |
| [GradeBook](Games/GradeBook) | Enter your courses and scores, get letter grades, a report card and your weighted GPA. | Type values, Enter | [PDF](docs/GradeBook-explained.pdf) |

## Learn from the code

Each program has a PDF in [docs/](docs) that explains **every single line** of its code in plain English, for complete beginners.
Open the PDF next to the program's `Program.cs` and follow along.

## What you need

- [.NET SDK 10](https://dotnet.microsoft.com/download) (check with `dotnet --version`)
- A terminal. **Windows Terminal or PowerShell** works best; the old `cmd` window may show the colors wrongly.

## Run from the terminal

```powershell
git clone https://github.com/marrwan2005-coder/csharp-team-project.git
cd csharp-team-project
dotnet run --project Games/Snake
dotnet run --project Games/GradeBook
```

The first run takes a few seconds to build. Press `Ctrl + C` to stop. For Snake, maximize the window first so the whole board fits.

## Run from VS Code (Run button)

1. Open the repository folder in VS Code (File → Open Folder) and install the **C# Dev Kit** extension if asked.
2. Open **Run and Debug** (`Ctrl + Shift + D`).
3. Pick **Run Snake** or **Run GradeBook** in the dropdown.
4. Press the green play button (or `F5`), then **click inside the terminal panel** so it has keyboard focus.

## Project layout

```
Games/
  Snake/        Program.cs + Snake.csproj
  GradeBook/    Program.cs + GradeBook.csproj
docs/
  <Name>-explained.pdf     (one line-by-line guide per program)
.vscode/        Run-button setup for VS Code
```

## Team

| Name | ID | Role |
|---|---|---|
| Marrwan Gamal Danewar | 223102814 | Team leader |
| Khaled Ibrahim El sherbiny Hassan | 223102718 | Member |
| Mohamed Wlaeed Saad Abugomaa | 223102810 | Member |
| Mohammad Wael Mohammad Abu Raya Yousef Alayek | 223103528 | Member |
