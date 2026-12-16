// Guess the Number - the computer picks 1-100 and you guess with hints. Loops and methods.

// Creates a random number maker, used to pick the secret number.
var random = new Random();
// Remembers the best (fewest) guesses so far.
int best = 0;                                   // fewest guesses in any round (0 = no round yet)

// A do-while loop: the body always runs once, then repeats while the player says yes.
do
// Start of the do-while loop.
{
    // Plays one round with a random secret from 1 to 100 (101 is left out) and saves the guess count.
    int tries = PlayRound(random.Next(1, 101));
    // If this is the first round or a new record, it becomes the best.
    if (best == 0 || tries < best) best = tries;
    // Prints the best result so far.
    Console.WriteLine($"Best so far: {best} guesses.");
    // Asks if the player wants another round (\n adds an empty line first).
    Console.Write("\nPlay again? (y/n): ");
// End of the loop body: repeats if the answer, in lower case, is "y".
} while (ReadText().ToLower() == "y");

// Says goodbye after the loop ends.
Console.WriteLine("Thanks for playing!");

// ===== methods =====

// Plays one round and returns how many guesses it took.
// PlayRound takes the secret number and gives back the number of guesses as a whole number.
static int PlayRound(int secret)
// Start of the PlayRound method.
{
    // Tells the player the round has started.
    Console.WriteLine("\nI'm thinking of a number from 1 to 100.");
    // Counts the guesses, starting at 0.
    int tries = 0;
    // Loops forever; the return inside ends it when the guess is right.
    while (true)
    // Start of the guessing loop.
    {
        // Asks for a guess on the same line.
        Console.Write("Your guess: ");
        // Tries to turn the text into a number called guess; rejects it if that fails or it is outside 1-100.
        if (!int.TryParse(ReadText(), out int guess) || guess < 1 || guess > 100)
        // Start of the block for a bad guess.
        {
            // Tells the player what kind of input is allowed.
            Console.WriteLine("Please type a whole number from 1 to 100.");
            // Jumps back to the top of the loop without counting the guess.
            continue;
        // End of the block for a bad guess.
        }
        // Counts this guess.
        tries++;
        // Checks if the guess is the secret number.
        if (guess == secret)
        // Start of the block for a correct guess.
        {
            // Prints how many guesses it took.
            Console.WriteLine($"Correct! You needed {tries} guesses.");
            // Gives back the guess count, which also ends the method.
            return tries;
        // End of the block for a correct guess.
        }
        // Prints a hint for a wrong guess.
        Console.WriteLine(Hint(guess, secret));
    // End of the guessing loop.
    }
// End of the PlayRound method.
}

// Says higher or lower, plus how close the guess is.
// Hint takes the guess and the secret and gives back a hint as text.
static string Hint(int guess, int secret)
// Start of the Hint method.
{
    // Works out how far the guess is from the secret (Math.Abs drops any minus sign).
    int gap = Math.Abs(guess - secret);
    // 3 or less away is "very hot", 10 or less is "warm", anything else is "cold".
    string warmth = gap <= 3 ? "very hot" : gap <= 10 ? "warm" : "cold";
    // Gives back "Higher" if the guess is too small, else "Lower", plus the warmth in brackets.
    return (guess < secret ? "Higher" : "Lower") + $" ({warmth})";
// End of the Hint method.
}

// Reads one line. If the input has ended (Ctrl+Z), the program stops.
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
