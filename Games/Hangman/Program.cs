// Hangman - uses only loops, arrays and methods (CH06, CH07, CH08).

string[] words = { "computer", "program", "array", "method", "loop", "variable", "console", "keyboard", "student", "university" };
const int MaxMistakes = 6;
var random = new Random();

do
{
    PlayRound(words[random.Next(words.Length)]);
    Console.Write("\nPlay again? (y/n): ");
} while ((Console.ReadLine() ?? "").Trim().ToLower() == "y");

Console.WriteLine("Thanks for playing!");

static void PlayRound(string word)
{
    char[] shown = new char[word.Length];          // the word with _ for unknown letters
    for (int i = 0; i < shown.Length; i++) shown[i] = '_';

    char[] tried = new char[26];                   // every letter guessed so far
    int triedCount = 0;
    int mistakes = 0;

    while (mistakes < MaxMistakes && Array.IndexOf(shown, '_') >= 0)
    {
        ClearScreen();
        DrawGallows(mistakes);
        Console.WriteLine("\nWord:  " + string.Join(" ", shown));
        Console.WriteLine("Tried: " + string.Join(" ", tried, 0, triedCount));
        Console.Write("\nGuess a letter: ");

        string input = (Console.ReadLine() ?? "").Trim().ToLower();
        if (input.Length != 1 || input[0] < 'a' || input[0] > 'z')
        {
            Pause("Please type a single letter a-z.");
            continue;
        }

        char letter = input[0];
        if (Array.IndexOf(tried, letter, 0, triedCount) >= 0)
        {
            Pause($"You already tried '{letter}'.");
            continue;
        }

        tried[triedCount++] = letter;
        bool found = false;
        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == letter) { shown[i] = letter; found = true; }
        }
        if (!found) mistakes++;
    }

    ClearScreen();
    DrawGallows(mistakes);
    Console.WriteLine("\nWord:  " + string.Join(" ", word.ToCharArray()));
    Console.ForegroundColor = mistakes < MaxMistakes ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine(mistakes < MaxMistakes ? "You won! 🎉" : "You lost!");
    Console.ResetColor();
}

static void Pause(string message)
{
    Console.WriteLine(message + " (press Enter)");
    Console.ReadLine();
}

static void DrawGallows(int mistakes)
{
    // Each stage reveals one more body part.
    string head = mistakes >= 1 ? "O" : " ";
    string body = mistakes >= 2 ? "|" : " ";
    string leftArm = mistakes >= 3 ? "/" : " ";
    string rightArm = mistakes >= 4 ? "\\" : " ";
    string leftLeg = mistakes >= 5 ? "/" : " ";
    string rightLeg = mistakes >= 6 ? "\\" : " ";

    Console.WriteLine("  +---+");
    Console.WriteLine("  |   |");
    Console.WriteLine($"  {head}   |");
    Console.WriteLine($" {leftArm}{body}{rightArm}  |");
    Console.WriteLine($" {leftLeg} {rightLeg}  |");
    Console.WriteLine("      |");
    Console.WriteLine("=========");
    Console.WriteLine($"Mistakes: {mistakes}/{MaxMistakes}");
}

static void ClearScreen()
{
    if (!Console.IsOutputRedirected) Console.Clear();
}
