// Speed Typer - type 10 words as fast as you can and see your words per minute. Arrays, loops, methods.

// An array of 20 practice words; this first line holds words 0 to 7.
string[] words = { "array", "loop", "method", "index", "value", "string", "integer", "random",
                   // More words in the list (indexes 8 to 14).
                   "console", "return", "while", "static", "boolean", "compile", "debug",
                   // The last words in the list (indexes 15 to 19), and the list ends.
                   "variable", "keyboard", "screen", "number", "letter" };
// A fixed number: the player types 10 words.
const int Rounds = 10;
// Creates a random number maker, used to pick the words.
var random = new Random();

// Prints the title and how to play.
Console.WriteLine("SPEED TYPER - type each word, then press Enter. Press Enter to start.");
// Waits for Enter before starting (the typed text is not used).
ReadText();

// Counts the correct words and the key presses typed for them.
int correct = 0, letters = 0;
// Remembers the start time, to measure the speed later.
DateTime start = DateTime.Now;
// Loops once per round, from 1 up to Rounds.
for (int i = 1; i <= Rounds; i++)
// Start of the round loop.
{
    // Picks a random word; random.Next(words.Length) gives an index from 0 to 19.
    string word = words[random.Next(words.Length)];
    // Shows the round number (2 wide), the word (padded to 10) and a > prompt.
    Console.Write($"{i,2}/{Rounds}  {word,-10} > ");
    // Reads what the player typed.
    string typed = ReadText();
    // Checks if the typed text matches the word exactly.
    if (typed == word)
    // Start of the block for a correct word.
    {
        // Adds one to the correct count.
        correct++;
        // Adds the word's letters plus one to the key press count.
        letters += word.Length + 1;             // +1 for the Enter key, like a space between words
    // End of the block for a correct word.
    }
    // Otherwise prints "missed" in red and shows what was typed.
    else Console.WriteLine($"           \e[91mmissed\e[0m (you typed \"{typed}\")");
// End of the round loop.
}

// Works out how many minutes the game took.
double minutes = (DateTime.Now - start).TotalMinutes;
// Works out words per minute; using 5.0 keeps the decimals in the division.
double wpm = letters / 5.0 / minutes;           // typing-test rule: 5 key presses = 1 word
// Prints how many words were right and the accuracy as a whole-number percent.
Console.WriteLine($"\nCorrect: {correct}/{Rounds}   Accuracy: {correct * 100 / Rounds}%");
// Prints the speed with no decimals (F0) and the animal rating.
Console.WriteLine($"Speed: {wpm:F0} words per minute - {Rating(wpm)}");

// ===== methods =====

// Turns a typing speed into a fun animal rating.
// Rating takes the words per minute as a decimal number and gives back a rating as text.
static string Rating(double wpm)
// Start of the Rating method.
{
    // Under 20 words per minute: turtle.
    if (wpm < 20) return "turtle, keep practising";
    // 20 to under 40: cat.
    if (wpm < 40) return "cat, nice";
    // 40 to under 60: horse.
    if (wpm < 60) return "horse, fast!";
    // 60 or more: cheetah.
    return "cheetah, amazing!";
// End of the Rating method.
}

// Reads one line the player typed, and stops the program if the input has ended.
// ReadText takes nothing and gives back the typed line as text.
static string ReadText()
// Start of the ReadText method.
{
    // Reads one line; string? means it can be null when there is no more input.
    string? line = Console.ReadLine();
    // If there is no more input, ends the whole program.
    if (line == null) Environment.Exit(0);
    // Gives back the line with spaces removed from both ends.
    return line.Trim();
// End of the ReadText method.
}
