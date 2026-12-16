// Memory Echo - watch a growing list of numbers, then type it back from memory. Arrays, loops, methods.

var random = new Random();
int[] sequence = new int[100];
int length = 0;                                 // how many numbers the list holds right now
int best = 0;

Console.WriteLine("MEMORY ECHO");
Console.WriteLine("Watch the numbers, then type them back with no spaces (like 3142). Press Enter to start.");
ReadText();

while (length < sequence.Length)
{
    sequence[length++] = random.Next(1, 5);     // add one new number from 1 to 4
    Show(sequence, length);
    Console.Write("Your answer: ");
    if (ReadText() != AsText(sequence, length))
    {
        Console.WriteLine($"\nWrong! It was {AsText(sequence, length)}.");
        break;
    }
    best = length;
    Console.WriteLine("Correct!");
    Thread.Sleep(600);
}
Console.WriteLine($"You remembered {best} numbers in a row.");

// ===== methods =====

// Flashes the numbers one by one, each in its own color, then hides them.
static void Show(int[] seq, int length)
{
    string[] colors = { "", "\e[91m", "\e[92m", "\e[94m", "\e[93m" };   // colors for 1, 2, 3, 4
    ClearScreen();
    Console.WriteLine($"Round {length}: watch...\n");
    for (int i = 0; i < length; i++)
    {
        Console.Write($" {colors[seq[i]]}{seq[i]}\e[0m");
        Thread.Sleep(700);
    }
    Thread.Sleep(800);
    ClearScreen();
    Console.WriteLine($"Round {length}: your turn.\n");
}

// Joins the first `length` numbers into text, like 3142.
static string AsText(int[] seq, int length)
{
    string text = "";
    for (int i = 0; i < length; i++) text += seq[i];
    return text;
}

static string ReadText()
{
    string? line = Console.ReadLine();
    if (line == null) Environment.Exit(0);
    return line.Trim();
}

static void ClearScreen()
{
    if (!Console.IsOutputRedirected) Console.Clear();
}
