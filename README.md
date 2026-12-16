# C# Console Games

Four small console games written in C# for a university *Structured Programming* course.
They stick to the basics from the course: **loops, arrays and methods**, with no classes of their own.
Snake, Hangman and Tetris use plain arrays only; GradeBook also uses simple `List<>` collections.
All four target .NET 10.

| Game | What it is | Controls | Code explained |
|------|-----------|----------|----------------|
| [Snake](Games/Snake) | Real-time snake. Eat food, grow, don't hit the wall or yourself. It speeds up as you score. | Arrow keys or WASD, `Esc` quits | [Snake-explained.pdf](docs/Snake-explained.pdf) |
| [Tetris](Games/Tetris) | Falling blocks. Rotate and slide pieces, clear full rows, level up. Shows the next piece. | Left/Right move, Up or `X` rotate, Down soft drop, `Space` hard drop, `Esc` quits | [Tetris-explained.pdf](docs/Tetris-explained.pdf) |
| [Hangman](Games/Hangman) | Guess the hidden word letter by letter. 6 mistakes and you lose. | Type a letter, press Enter | [Hangman-explained.pdf](docs/Hangman-explained.pdf) |
| [GradeBook](Games/GradeBook) | Enter your courses and scores, get letter grades, a report card and your weighted GPA. | Type values, press Enter | [GradeBook-explained.pdf](docs/GradeBook-explained.pdf) |

## Learn from the code

Each game has its own PDF in [docs/](docs) that explains **every single line** of its code in plain English, for complete beginners,
plus a set of "ideas you need first" cards (variables, arrays, loops, methods and so on). Open the PDF next to the game's `Program.cs` and follow along.

## What you need

- [.NET SDK 10](https://dotnet.microsoft.com/download) (check with `dotnet --version`)
- A terminal. **Windows Terminal or PowerShell** works best; the old `cmd` window may show the colors wrongly.

## Play from the terminal

```powershell
git clone https://github.com/marrwan2005-coder/csharp-console-games.git
cd csharp-console-games
dotnet run --project Games/Tetris
```

Swap `Tetris` for `Snake`, `Hangman` or `GradeBook` to play the others. The first run takes a few seconds to build.
Press `Ctrl + C` to stop any game. For Snake and Tetris, maximize the window first so the whole board fits.

## Play from VS Code (Run button)

1. Open the repository folder in VS Code (File → Open Folder) and install the **C# Dev Kit** extension if asked.
2. Open **Run and Debug** (`Ctrl + Shift + D`).
3. Pick **Run Tetris**, **Run Snake**, **Run Hangman** or **Run GradeBook** in the dropdown.
4. Press the green play button (or `F5`). The game opens in the terminal panel at the bottom.
5. **Click inside the terminal panel** so it has keyboard focus, then play.

## Project layout

```
Games/
  Snake/        Program.cs + Snake.csproj
  Tetris/       Program.cs + Tetris.csproj
  Hangman/      Program.cs + Hangman.csproj
  GradeBook/    Program.cs + GradeBook.csproj
docs/
  Snake-explained.pdf   Tetris-explained.pdf   Hangman-explained.pdf   GradeBook-explained.pdf
.vscode/        Run-button setup for VS Code
```
