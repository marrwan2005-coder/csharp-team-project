// Rock Paper Scissors - first to 3 wins against the computer. Arrays, loops and methods.

string[] names = { "Rock", "Paper", "Scissors" };
var random = new Random();
int you = 0, cpu = 0;

Console.WriteLine("ROCK PAPER SCISSORS - first to 3 wins.");
while (you < 3 && cpu < 3)
{
    Console.Write("\n1 = Rock, 2 = Paper, 3 = Scissors: ");
    int pick = ReadChoice();
    if (pick < 0) { Console.WriteLine("Please type 1, 2 or 3."); continue; }

    int comp = random.Next(3);
    Console.WriteLine($"You: {names[pick]}   Computer: {names[comp]}");

    int result = Winner(pick, comp);
    if (result == 1) { you++; Console.WriteLine("You win this round."); }
    else if (result == -1) { cpu++; Console.WriteLine("Computer wins this round."); }
    else Console.WriteLine("Draw.");
    Console.WriteLine($"Score: you {you} - {cpu} computer");
}

Console.WriteLine(you == 3 ? "\nYou won the match!" : "\nThe computer won the match.");

// ===== methods =====

// 1 if a beats b, -1 if b beats a, 0 for a draw. 0 = Rock, 1 = Paper, 2 = Scissors.
static int Winner(int a, int b)
{
    if (a == b) return 0;
    return (a - b + 3) % 3 == 1 ? 1 : -1;      // each choice beats the one just before it
}

// Reads 1-3 and returns 0-2, or -1 if the input is not valid.
static int ReadChoice()
{
    string? line = Console.ReadLine();
    if (line == null) Environment.Exit(0);
    if (int.TryParse(line.Trim(), out int n) && n >= 1 && n <= 3) return n - 1;
    return -1;
}
