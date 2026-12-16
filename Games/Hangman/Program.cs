// Hangman - uses only loops, arrays and methods (CH06, CH07, CH08).

// An array holding the secret words the game can choose from.
string[] words = { "computer", "program", "array", "method", "loop", "variable", "console", "keyboard", "student", "university" };
// A fixed number (constant): after 6 wrong guesses the player loses.
const int MaxMistakes = 6;
// Create a random number maker, used to pick a word.
var random = new Random();

// A do-while loop: play a round first, then ask about playing again (it always runs at least once).
do
// Start of the do-while loop that plays rounds.
{
    // Pick a random index (0 to Length - 1), take that word, and play one round with it.
    PlayRound(words[random.Next(words.Length)]);
    // Ask the player if they want another round.
    Console.Write("\nPlay again? (y/n): ");
// End of the loop: read the answer (empty if null), tidy it, and repeat only if it is "y".
} while ((Console.ReadLine() ?? "").Trim().ToLower() == "y");

// Say goodbye once the player stops.
Console.WriteLine("Thanks for playing!");

// Plays one full round of Hangman with the given secret word.
// PlayRound takes the secret word and gives nothing back (void).
static void PlayRound(string word)
// Start of the PlayRound method.
{
    // Make a char array as long as the word, to hold what the player can see.
    char[] shown = new char[word.Length];          // the word with _ for unknown letters
    // Fill every spot with '_' because no letters are known yet.
    for (int i = 0; i < shown.Length; i++) shown[i] = '_';

    // Make room for up to 26 guessed letters (one for each letter a-z).
    char[] tried = new char[26];                   // every letter guessed so far
    // How many letters have been guessed so far.
    int triedCount = 0;
    // How many wrong guesses the player has made.
    int mistakes = 0;

    // Keep going while mistakes are under the limit and the word still has a '_' (IndexOf gives -1 if not).
    while (mistakes < MaxMistakes && Array.IndexOf(shown, '_') >= 0)
    // Start of the guessing loop.
    {
        // Wipe the console so everything is drawn fresh.
        ClearScreen();
        // Draw the gallows with one body part for each mistake.
        DrawGallows(mistakes);
        // Print the word so far, with a space between the letters.
        Console.WriteLine("\nWord:  " + string.Join(" ", shown));
        // Print the letters tried so far (only the first triedCount spots of the array).
        Console.WriteLine("Tried: " + string.Join(" ", tried, 0, triedCount));
        // Ask the player for a letter.
        Console.Write("\nGuess a letter: ");

        // Read the guess (empty text if null), remove spaces at both ends and make it lowercase.
        string input = (Console.ReadLine() ?? "").Trim().ToLower();
        // The guess is bad if it is not exactly one character from a to z.
        if (input.Length != 1 || input[0] < 'a' || input[0] > 'z')
        // Start of the bad-guess block.
        {
            // Show a hint and wait for Enter.
            Pause("Please type a single letter a-z.");
            // Skip the rest of this pass and ask for a new guess.
            continue;
        // End of the bad-guess block.
        }

        // Take the single character out of the text.
        char letter = input[0];
        // Search the guessed letters (first triedCount spots); a result of 0 or more means it was found.
        if (Array.IndexOf(tried, letter, 0, triedCount) >= 0)
        // Start of the already-tried block.
        {
            // Tell the player they already guessed this letter and wait for Enter.
            Pause($"You already tried '{letter}'.");
            // Skip the rest of this pass and ask for a new guess.
            continue;
        // End of the already-tried block.
        }

        // Save the letter in the next free spot, then add one to triedCount (that is what ++ does).
        tried[triedCount++] = letter;
        // Assume the letter is not in the word until it is found.
        bool found = false;
        // Go through every letter of the secret word.
        for (int i = 0; i < word.Length; i++)
        // Start of the loop over the word's letters.
        {
            // If this letter matches, show it in the same spot and remember it was found.
            if (word[i] == letter) { shown[i] = letter; found = true; }
        // End of the loop over the word's letters.
        }
        // If the letter was nowhere in the word, count one more mistake.
        if (!found) mistakes++;
    // End of the guessing loop.
    }

    // Clear the screen for the end of the round.
    ClearScreen();
    // Draw the gallows one last time.
    DrawGallows(mistakes);
    // Print the full secret word, with a space between the letters.
    Console.WriteLine("\nWord:  " + string.Join(" ", word.ToCharArray()));
    // Use green text for a win (mistakes under the limit) or red text for a loss.
    Console.ForegroundColor = mistakes < MaxMistakes ? ConsoleColor.Green : ConsoleColor.Red;
    // Print the result of the round.
    Console.WriteLine(mistakes < MaxMistakes ? "You won! 🎉" : "You lost!");
    // Put the text colour back to normal.
    Console.ResetColor();
// End of the PlayRound method.
}

// Shows a message and waits until the player presses Enter.
// Pause takes the message text and gives nothing back (void).
static void Pause(string message)
// Start of the Pause method.
{
    // Print the message with a reminder to press Enter.
    Console.WriteLine(message + " (press Enter)");
    // Wait for Enter; whatever was typed is ignored.
    Console.ReadLine();
// End of the Pause method.
}

// Draws the gallows picture, adding body parts as the mistakes go up.
// DrawGallows takes the number of mistakes and gives nothing back (void).
static void DrawGallows(int mistakes)
// Start of the DrawGallows method.
{
    // Each stage reveals one more body part.
    // Show the head after 1 mistake, otherwise a space.
    string head = mistakes >= 1 ? "O" : " ";
    // Show the body after 2 mistakes.
    string body = mistakes >= 2 ? "|" : " ";
    // Show the left arm after 3 mistakes.
    string leftArm = mistakes >= 3 ? "/" : " ";
    // Show the right arm after 4 mistakes; "\\" is how one backslash is written in C#.
    string rightArm = mistakes >= 4 ? "\\" : " ";
    // Show the left leg after 5 mistakes.
    string leftLeg = mistakes >= 5 ? "/" : " ";
    // Show the right leg after 6 mistakes (one backslash again).
    string rightLeg = mistakes >= 6 ? "\\" : " ";

    // Print the top beam of the gallows.
    Console.WriteLine("  +---+");
    // Print the rope on the left and the pole on the right.
    Console.WriteLine("  |   |");
    // Print the head (or a space) and the pole.
    Console.WriteLine($"  {head}   |");
    // Print the left arm, body and right arm side by side, then the pole.
    Console.WriteLine($" {leftArm}{body}{rightArm}  |");
    // Print the two legs and the pole.
    Console.WriteLine($" {leftLeg} {rightLeg}  |");
    // Print one more piece of the pole.
    Console.WriteLine("      |");
    // Print the ground.
    Console.WriteLine("=========");
    // Print how many mistakes were made out of the 6 allowed.
    Console.WriteLine($"Mistakes: {mistakes}/{MaxMistakes}");
// End of the DrawGallows method.
}

// Clears the console, but only when the program is showing on a real screen.
// ClearScreen takes nothing and gives nothing back (void).
static void ClearScreen()
// Start of the ClearScreen method.
{
    // If the output goes to a real window (not into a file), wipe the screen.
    if (!Console.IsOutputRedirected) Console.Clear();
// End of the ClearScreen method.
}
