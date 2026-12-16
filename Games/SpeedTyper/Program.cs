// Speed Typer - type 10 words as fast as you can and see your words per minute. Arrays, loops, methods.

string[] words = { "array", "loop", "method", "index", "value", "string", "integer", "random",
                   "console", "return", "while", "static", "boolean", "compile", "debug",
                   "variable", "keyboard", "screen", "number", "letter" };
const int Rounds = 10;
var random = new Random();

Console.WriteLine("SPEED TYPER - type each word, then press Enter. Press Enter to start.");
ReadText();

int correct = 0, letters = 0;
DateTime start = DateTime.Now;
for (int i = 1; i <= Rounds; i++)
{
    string word = words[random.Next(words.Length)];
    Console.Write($"{i,2}/{Rounds}  {word,-10} > ");
    string typed = ReadText();
    if (typed == word)
    {
        correct++;
        letters += word.Length + 1;             // +1 for the Enter key, like a space between words
    }
    else Console.WriteLine($"           \e[91mmissed\e[0m (you typed \"{typed}\")");
}

double minutes = (DateTime.Now - start).TotalMinutes;
double wpm = letters / 5.0 / minutes;           // typing-test rule: 5 key presses = 1 word
Console.WriteLine($"\nCorrect: {correct}/{Rounds}   Accuracy: {correct * 100 / Rounds}%");
Console.WriteLine($"Speed: {wpm:F0} words per minute - {Rating(wpm)}");

// ===== methods =====

static string Rating(double wpm)
{
    if (wpm < 20) return "turtle, keep practising";
    if (wpm < 40) return "cat, nice";
    if (wpm < 60) return "horse, fast!";
    return "cheetah, amazing!";
}

static string ReadText()
{
    string? line = Console.ReadLine();
    if (line == null) Environment.Exit(0);
    return line.Trim();
}
