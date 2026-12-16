// Guess the Number - the computer picks 1-100 and you guess with hints. Loops and methods.

var random = new Random();
int best = 0;                                   // fewest guesses in any round (0 = no round yet)

do
{
    int tries = PlayRound(random.Next(1, 101));
    if (best == 0 || tries < best) best = tries;
    Console.WriteLine($"Best so far: {best} guesses.");
    Console.Write("\nPlay again? (y/n): ");
} while (ReadText().ToLower() == "y");

Console.WriteLine("Thanks for playing!");

// ===== methods =====

// Plays one round and returns how many guesses it took.
static int PlayRound(int secret)
{
    Console.WriteLine("\nI'm thinking of a number from 1 to 100.");
    int tries = 0;
    while (true)
    {
        Console.Write("Your guess: ");
        if (!int.TryParse(ReadText(), out int guess) || guess < 1 || guess > 100)
        {
            Console.WriteLine("Please type a whole number from 1 to 100.");
            continue;
        }
        tries++;
        if (guess == secret)
        {
            Console.WriteLine($"Correct! You needed {tries} guesses.");
            return tries;
        }
        Console.WriteLine(Hint(guess, secret));
    }
}

// Says higher or lower, plus how close the guess is.
static string Hint(int guess, int secret)
{
    int gap = Math.Abs(guess - secret);
    string warmth = gap <= 3 ? "very hot" : gap <= 10 ? "warm" : "cold";
    return (guess < secret ? "Higher" : "Lower") + $" ({warmth})";
}

// Reads one line. If the input has ended (Ctrl+Z), the program stops.
static string ReadText()
{
    string? line = Console.ReadLine();
    if (line == null) Environment.Exit(0);
    return line.Trim();
}
