# C# Console Games

Eighteen small console games, a grade calculator and a launcher menu, written in C# for a university *Structured Programming* course.
They stick to the basics from the course: **loops, arrays and methods**, with no classes of their own.
GradeBook also uses simple `List<>` collections; everything else uses plain arrays. All of them target .NET 10.

### Action (real-time)

| Game | What it is | Controls | Code explained |
|------|-----------|----------|----------------|
| [Snake](Games/Snake) | Eat food, grow, don't hit the wall or yourself. It speeds up as you score. | Arrow keys or WASD, `Esc` quits | [PDF](docs/Snake-explained.pdf) |
| [Tetris](Games/Tetris) | Falling blocks. Rotate and slide pieces, clear full rows, level up. Shows the next piece. | Left/Right move, Up or `X` rotate, Down soft drop, `Space` hard drop, `Esc` quits | [PDF](docs/Tetris-explained.pdf) |
| [DotChase](Games/DotChase) | Eat every dot in the maze while three chasers hunt you. Power dots (`o`) let you eat them for a short time. 3 lives. | Arrow keys or WASD, `Esc` quits | [PDF](docs/DotChase-explained.pdf) |
| [MeteorDodge](Games/MeteorDodge) | Steer your ship left and right to dodge falling meteors. More and faster as you score. | Left/Right or A/D, `Esc` quits | [PDF](docs/MeteorDodge-explained.pdf) |
| [BrickBreaker](Games/BrickBreaker) | Bounce the ball off your paddle and break all 120 bricks. 3 lives. | Left/Right, `Esc` quits | [PDF](docs/BrickBreaker-explained.pdf) |

### Board and puzzle

| Game | What it is | Controls | Code explained |
|------|-----------|----------|----------------|
| [TicTacToe](Games/TicTacToe) | You (X) against a computer that wins when it can and blocks you when it must. | Type 1-9, Enter | [PDF](docs/TicTacToe-explained.pdf) |
| [FourInARow](Games/FourInARow) | Two players drop discs into 7 columns; first to line up four wins. | Type a column 1-7, Enter | [PDF](docs/FourInARow-explained.pdf) |
| [Minefield](Games/Minefield) | Open every safe square of a 9×9 field without hitting one of the 10 mines. The first square is always safe. | Arrows move, `Space` opens, `F` flags, `Esc` quits | [PDF](docs/Minefield-explained.pdf) |
| [SlidingPuzzle](Games/SlidingPuzzle) | Slide the tiles 1-15 back into order. Tiles in the right place turn green. | Arrow keys, `Esc` quits | [PDF](docs/SlidingPuzzle-explained.pdf) |
| [MazeRun](Games/MazeRun) | Escape a brand-new random maze every game. Counts your steps and seconds. | Arrow keys, `Esc` quits | [PDF](docs/MazeRun-explained.pdf) |
| [SeaBattle](Games/SeaBattle) | Find and sink 4 hidden ships on an 8×8 sea in 35 shots. | Type a square like `B5`, Enter | [PDF](docs/SeaBattle-explained.pdf) |
| [CodeBreaker](Games/CodeBreaker) | Crack a secret 4-digit code in 10 tries using EXACT and CLOSE clues. | Type 4 digits, Enter | [PDF](docs/CodeBreaker-explained.pdf) |

### Quick games

| Game | What it is | Controls | Code explained |
|------|-----------|----------|----------------|
| [Hangman](Games/Hangman) | Guess the hidden word letter by letter. 6 mistakes and you lose. | Type a letter, Enter | [PDF](docs/Hangman-explained.pdf) |
| [Blackjack](Games/Blackjack) | Get closer to 21 than the dealer without going over. Keeps a win/loss count. | `h` hit, `s` stand, Enter | [PDF](docs/Blackjack-explained.pdf) |
| [GuessNumber](Games/GuessNumber) | Find the secret number from 1 to 100 with higher/lower and hot/cold hints. | Type a number, Enter | [PDF](docs/GuessNumber-explained.pdf) |
| [RockPaperScissors](Games/RockPaperScissors) | First to 3 wins against the computer. | Type 1-3, Enter | [PDF](docs/RockPaperScissors-explained.pdf) |
| [MemoryEcho](Games/MemoryEcho) | Watch a growing list of colored numbers, then type it back from memory. | Type the numbers, Enter | [PDF](docs/MemoryEcho-explained.pdf) |
| [SpeedTyper](Games/SpeedTyper) | Type 10 words as fast as you can and get your words per minute. | Type each word, Enter | [PDF](docs/SpeedTyper-explained.pdf) |

### Tools

| Program | What it is | Controls | Code explained |
|------|-----------|----------|----------------|
| [GradeBook](Games/GradeBook) | Enter your courses and scores, get letter grades, a report card and your weighted GPA. | Type values, Enter | [PDF](docs/GradeBook-explained.pdf) |
| [Library](Games/Library) | A menu of every game here. Type a number to play, press Enter to come back. | Type a number, `q` quits | [PDF](docs/Library-explained.pdf) |

## Learn from the code

Each program has its own PDF in [docs/](docs) that explains **every single line** of its code in plain English, for complete beginners,
plus a set of "ideas you need first" cards (variables, arrays, loops, methods and so on). Open the PDF next to the game's `Program.cs` and follow along.
The quick games are the easiest to start with; MazeRun and Minefield show recursion (a method that calls itself).

## What you need

- [.NET SDK 10](https://dotnet.microsoft.com/download) (check with `dotnet --version`)
- A terminal. **Windows Terminal or PowerShell** works best; the old `cmd` window may show the colors wrongly.

## Play from the terminal

```powershell
git clone https://github.com/marrwan2005-coder/csharp-console-games.git
cd csharp-console-games
dotnet run --project Games/Tetris
```

Or open the menu of all games: `dotnet run --project Games/Library` (run it from inside the repository folder).

Swap `Tetris` for any folder name in the tables above (for example `Games/Minefield`). The first run takes a few seconds to build.
Press `Ctrl + C` to stop any game. For the real-time games and MazeRun, maximize the window first so the whole board fits.

## Play from VS Code (Run button)

1. Open the repository folder in VS Code (File → Open Folder) and install the **C# Dev Kit** extension if asked.
2. Open **Run and Debug** (`Ctrl + Shift + D`).
3. Pick a game in the dropdown, for example **Run Tetris** or **Run Minefield**.
4. Press the green play button (or `F5`). The game opens in the terminal panel at the bottom.
5. **Click inside the terminal panel** so it has keyboard focus, then play.

## Project layout

```
Games/
  <Name>/       Program.cs + <Name>.csproj   (one folder per program, 20 in total)
docs/
  <Name>-explained.pdf                       (one line-by-line guide per game)
.vscode/        Run-button setup for VS Code
```

## Team

| Name | ID | Role |
|---|---|---|
| Marrwan Gamal Danewar | 223102814 | Team leader |
| Khaled Ibrahim El sherbiny Hassan | 223102718 | Member |
| Mohamed Wlaeed Saad Abugomaa | 223102810 | Member |
