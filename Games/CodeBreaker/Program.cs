// Code Breaker - crack a secret 4-digit code (all digits different) in 10 tries. Arrays, loops, methods.

const int Length = 4, MaxTries = 10;
var random = new Random();
int[] secret = MakeSecret(random);

Console.WriteLine("CODE BREAKER");
Console.WriteLine("Guess the 4-digit code. All 4 digits are different.");
Console.WriteLine("EXACT = right digit in the right place, CLOSE = right digit in the wrong place.\n");

for (int attempt = 1; attempt <= MaxTries; attempt++)
{
    int[] guess = ReadGuess(attempt);
    int exact = 0, close = 0;
    Score(secret, guess, ref exact, ref close);
    Console.WriteLine($"         EXACT {exact}   CLOSE {close}");
    if (exact == Length)
    {
        Console.WriteLine($"\nCracked it in {attempt} tries!");
        return;
    }
}
Console.WriteLine($"\nOut of tries. The code was {string.Join("", secret)}.");

// ===== methods =====

// Picks 4 different digits: shuffle 0-9 and keep the first four.
static int[] MakeSecret(Random random)
{
    int[] digits = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
    for (int i = digits.Length - 1; i > 0; i--)
    {
        int j = random.Next(i + 1);
        (digits[i], digits[j]) = (digits[j], digits[i]);
    }
    int[] code = new int[Length];
    Array.Copy(digits, code, Length);
    return code;
}

// Asks until the player types 4 different digits.
static int[] ReadGuess(int attempt)
{
    while (true)
    {
        Console.Write($"Try {attempt,2}: ");
        string? line = Console.ReadLine();
        if (line == null) Environment.Exit(0);
        line = line.Trim();
        int[] guess = new int[Length];
        bool ok = line.Length == Length;
        for (int i = 0; ok && i < Length; i++)
        {
            if (line[i] < '0' || line[i] > '9' || line.IndexOf(line[i]) != i) ok = false;
            else guess[i] = line[i] - '0';
        }
        if (ok) return guess;
        Console.WriteLine("         Type 4 different digits, like 0715.");
    }
}

// Counts digits in the right place (exact) and digits in the code but elsewhere (close).
static void Score(int[] secret, int[] guess, ref int exact, ref int close)
{
    for (int i = 0; i < Length; i++)
    {
        if (guess[i] == secret[i]) exact++;
        else if (Array.IndexOf(secret, guess[i]) >= 0) close++;
    }
}
