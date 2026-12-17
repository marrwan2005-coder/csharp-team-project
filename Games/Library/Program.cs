// Game Library - pick any game from a menu and play it; when it ends you come back here. Arrays, loops, methods.
// Bring in System.Diagnostics so we can start the games as separate programs.
using System.Diagnostics;

// The folder name of every game, in the order they appear in the menu.
string[] names = { "Snake", "Tetris", "DotChase", "MeteorDodge", "BrickBreaker", "Minefield", "SlidingPuzzle", "MazeRun",
                   // The board and logic games.
                   "TicTacToe", "FourInARow", "SeaBattle", "CodeBreaker",
                   // The quick games and the grade calculator.
                   "Hangman", "Blackjack", "GuessNumber", "RockPaperScissors", "MemoryEcho", "SpeedTyper", "GradeBook" };
// A one-line description for each game; spot i here belongs to spot i in the names array.
string[] blurbs = { "eat food, grow, do not hit yourself", "falling blocks, clear the rows", "eat every dot, dodge the chasers", "dodge falling meteors",
                    // The descriptions for the next four games.
                    "break every brick with the ball", "open every safe square", "slide the tiles into order", "escape a random maze",
                    // The descriptions for the board and logic games.
                    "you against a clever computer", "two players, line up four", "sink the hidden ships", "crack the secret code",
                    // The descriptions for the quick games and the tool.
                    "guess the hidden word", "beat the dealer to 21", "find the secret number", "first to 3 wins",
                    // The last three descriptions.
                    "repeat the growing list", "type fast, get your speed", "report card and GPA" };

// Look for the Games folder, starting where the program was run and going up.
string? games = FindGames();
// If we could not find it, explain and stop.
if (games == null)
// Start of the block that handles a missing Games folder.
{
    // Tell the player where to run the library from.
    Console.WriteLine("Run this from inside the csharp-console-games folder.");
    // Stop the program.
    return;
// End of the missing-folder block.
}

// Keep showing the menu until the player quits.
while (true)
// Start of the menu loop; each pass is one visit to the menu.
{
    // Clear the screen so the menu starts at the top.
    ClearScreen();
    // Print the menu title (the \n adds an empty line after it).
    Console.WriteLine("GAME LIBRARY\n");
    // Loop over every game to print one menu line for it.
    for (int i = 0; i < names.Length; i++)
        // Print the number (i + 1 because people count from 1), the name padded to 18 characters, and the description.
        Console.WriteLine($"{i + 1,2}. {names[i],-18} {blurbs[i]}");
    // Ask for a choice (the \n adds an empty line first).
    Console.Write("\nType a number to play, or q to quit: ");
    // Read what the player typed (null if the input has ended).
    string? line = Console.ReadLine();
    // Leave the menu loop on end of input or when the player types q.
    if (line == null || line.Trim().ToLower() == "q") break;
    // If the text is not a number in the menu range, explain, wait a moment and show the menu again.
    if (!int.TryParse(line.Trim(), out int pick) || pick < 1 || pick > names.Length)
    // Start of the block that handles a bad choice.
    {
        // Tell the player what to type.
        Console.WriteLine("Please type a number from the list.");
        // Pause 1200 milliseconds so the message can be read.
        Thread.Sleep(1200);
        // Go back to the top of the menu loop.
        continue;
    // End of the bad-choice block.
    }
    // Run the chosen game (pick - 1 because arrays start at 0).
    Play(games, names[pick - 1]);
// End of the menu loop.
}
// Say goodbye after the loop ends.
Console.WriteLine("Bye!");

// ===== methods =====

// Walks up from the current folder until it finds the Games folder; gives back null if it never does.
// Method that takes nothing and gives back the Games folder path, or null (the ? after string allows that).
static string? FindGames()
// Start of the FindGames method.
{
    // Start the search in the folder the program was run from.
    string? dir = Directory.GetCurrentDirectory();
    // Keep going while there is still a folder to look in.
    while (dir != null)
    // Start of the search loop.
    {
        // If this folder has Games/Snake inside, this is the right place, so give back its Games folder.
        if (Directory.Exists(Path.Combine(dir, "Games", "Snake"))) return Path.Combine(dir, "Games");
        // Otherwise move up one folder (this gives null at the top of the drive).
        dir = Path.GetDirectoryName(dir);
    // End of the search loop.
    }
    // We went all the way up and found nothing.
    return null;
// End of the FindGames method.
}

// Starts one game as its own program, waits until it ends, then waits for Enter.
// Method that takes the Games folder and a game's name, and gives back nothing.
static void Play(string games, string name)
// Start of the Play method.
{
    // Clear the screen so the game starts on a clean window.
    ClearScreen();
    // Describe the program to start: dotnet run --project <that game's folder>.
    var info = new ProcessStartInfo("dotnet", $"run --project \"{Path.Combine(games, name)}\"");
    // Run it inside this same window instead of opening a new one.
    info.UseShellExecute = false;
    // Start the game (it can give back null if it fails to start).
    Process? game = Process.Start(info);
    // Wait here until the game finishes (the ? skips this if it never started).
    game?.WaitForExit();
    // Ask the player to press Enter so the game's last message can be read.
    Console.Write("\nPress Enter to go back to the library. ");
    // Wait for Enter.
    Console.ReadLine();
// End of the Play method.
}

// Wipes the screen so each menu starts at the top.
// Method that takes nothing and gives back nothing (void).
static void ClearScreen()
// Start of the ClearScreen method.
{
    // Only clear when output goes to a real console window, not to a file.
    if (!Console.IsOutputRedirected) Console.Clear();
// End of the ClearScreen method.
}
