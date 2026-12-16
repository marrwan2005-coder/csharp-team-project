// Code Breaker - crack a secret 4-digit code (all digits different) in 10 tries. Arrays, loops, methods.

// Fixed numbers: the code has 4 digits and the player gets 10 tries.
const int Length = 4, MaxTries = 10;
// Make a random number maker for building the secret code.
var random = new Random();
// Make the secret code: an array of 4 different digits.
int[] secret = MakeSecret(random);

// Print the game title.
Console.WriteLine("CODE BREAKER");
// Explain what the player has to do.
Console.WriteLine("Guess the 4-digit code. All 4 digits are different.");
// Explain what EXACT and CLOSE mean, then leave an empty line.
Console.WriteLine("EXACT = right digit in the right place, CLOSE = right digit in the wrong place.\n");

// Loop once for each try, counting attempt from 1 up to 10.
for (int attempt = 1; attempt <= MaxTries; attempt++)
// Start of the loop that handles one guess per pass.
{
    // Ask for a guess until it is valid, and keep it as an array of 4 digits.
    int[] guess = ReadGuess(attempt);
    // Start both counters at 0 for this guess.
    int exact = 0, close = 0;
    // Compare the guess with the secret; ref lets the method change exact and close.
    Score(secret, guess, ref exact, ref close);
    // Show how many digits were exact and how many were close.
    Console.WriteLine($"         EXACT {exact}   CLOSE {close}");
    // If all 4 digits are exact, the code is cracked.
    if (exact == Length)
    // Start of the block that runs when the player wins.
    {
        // Print the win message with the number of tries used.
        Console.WriteLine($"\nCracked it in {attempt} tries!");
        // Stop the program here because the game is won.
        return;
    // End of the win block.
    }
// End of the loop over the tries.
}
// All tries are used up, so show the secret code joined into one piece of text.
Console.WriteLine($"\nOut of tries. The code was {string.Join("", secret)}.");

// ===== methods =====

// Picks 4 different digits: shuffle 0-9 and keep the first four.
// Method that takes the random maker and gives back an array of 4 whole numbers.
static int[] MakeSecret(Random random)
// Start of the MakeSecret method.
{
    // An array holding all ten digits from 0 to 9.
    int[] digits = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
    // Loop backwards from the last position (digits.Length - 1, since positions start at 0) down to 1.
    for (int i = digits.Length - 1; i > 0; i--)
    // Start of the shuffle loop.
    {
        // Pick a random position from 0 to i.
        int j = random.Next(i + 1);
        // Swap the digits at positions i and j.
        (digits[i], digits[j]) = (digits[j], digits[i]);
    // End of the shuffle loop.
    }
    // Make a new array with room for 4 digits.
    int[] code = new int[Length];
    // Copy the first 4 shuffled digits into the new array.
    Array.Copy(digits, code, Length);
    // Give back the secret code.
    return code;
// End of the MakeSecret method.
}

// Asks until the player types 4 different digits.
// Method that takes the try number and gives back the guess as an array of whole numbers.
static int[] ReadGuess(int attempt)
// Start of the ReadGuess method.
{
    // Loop forever; the only way out is the return when the guess is valid.
    while (true)
    // Start of the loop that keeps asking.
    {
        // Show the try number, 2 wide so the lines stay lined up.
        Console.Write($"Try {attempt,2}: ");
        // Read what the player typed; the ? means it can be null if input has ended.
        string? line = Console.ReadLine();
        // If there is no more input at all, close the program.
        if (line == null) Environment.Exit(0);
        // Cut off any spaces at the start and end.
        line = line.Trim();
        // Make an array with room for the 4 guessed digits.
        int[] guess = new int[Length];
        // The guess is only okay so far if it is exactly 4 characters long.
        bool ok = line.Length == Length;
        // Check each character, but stop early as soon as ok turns false.
        for (int i = 0; ok && i < Length; i++)
        // Start of the loop that checks each character.
        {
            // Not a digit, or the same digit already seen earlier, makes the guess not okay.
            if (line[i] < '0' || line[i] > '9' || line.IndexOf(line[i]) != i) ok = false;
            // Otherwise turn the character into its number (subtracting '0' gives 0 to 9).
            else guess[i] = line[i] - '0';
        // End of the character-checking loop.
        }
        // If every check passed, give back the guess.
        if (ok) return guess;
        // Otherwise tell the player what a good guess looks like, then ask again.
        Console.WriteLine("         Type 4 different digits, like 0715.");
    // End of the loop that keeps asking.
    }
// End of the ReadGuess method.
}

// Counts digits in the right place (exact) and digits in the code but elsewhere (close).
// Method that takes the secret and the guess, and fills in exact and close through ref.
static void Score(int[] secret, int[] guess, ref int exact, ref int close)
// Start of the Score method.
{
    // Loop over each of the 4 positions.
    for (int i = 0; i < Length; i++)
    // Start of the position loop.
    {
        // Same digit in the same place counts as exact.
        if (guess[i] == secret[i]) exact++;
        // Otherwise, if the digit is somewhere else in the secret, it counts as close.
        else if (Array.IndexOf(secret, guess[i]) >= 0) close++;
    // End of the position loop.
    }
// End of the Score method.
}
