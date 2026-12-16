// Rock Paper Scissors - first to 3 wins against the computer. Arrays, loops and methods.

// An array of the 3 choice names: index 0 is Rock, 1 is Paper, 2 is Scissors.
string[] names = { "Rock", "Paper", "Scissors" };
// Create a random number maker for the computer's choice.
var random = new Random();
// Scores: rounds won by the player (you) and by the computer (cpu).
int you = 0, cpu = 0;

// Print the game title and the rule.
Console.WriteLine("ROCK PAPER SCISSORS - first to 3 wins.");
// Keep playing rounds until someone reaches 3 wins.
while (you < 3 && cpu < 3)
// Start of the loop that plays one round.
{
    // Show the choices and ask the player to pick one.
    Console.Write("\n1 = Rock, 2 = Paper, 3 = Scissors: ");
    // Read the player's choice as 0-2, or -1 if it was not valid.
    int pick = ReadChoice();
    // If the choice was not valid, show a hint and start the round again.
    if (pick < 0) { Console.WriteLine("Please type 1, 2 or 3."); continue; }

    // The computer picks a random number from 0 to 2 (Next(3) never gives 3).
    int comp = random.Next(3);
    // Print both choices by looking up their names in the array.
    Console.WriteLine($"You: {names[pick]}   Computer: {names[comp]}");

    // Find out who won: 1 for the player, -1 for the computer, 0 for a draw.
    int result = Winner(pick, comp);
    // The player won the round: add one to their score.
    if (result == 1) { you++; Console.WriteLine("You win this round."); }
    // The computer won the round: add one to its score.
    else if (result == -1) { cpu++; Console.WriteLine("Computer wins this round."); }
    // Otherwise both picked the same thing: a draw.
    else Console.WriteLine("Draw.");
    // Print the current score.
    Console.WriteLine($"Score: you {you} - {cpu} computer");
// End of the round loop.
}

// If the player has 3 wins they won the match, otherwise the computer did.
Console.WriteLine(you == 3 ? "\nYou won the match!" : "\nThe computer won the match.");

// ===== methods =====

// 1 if a beats b, -1 if b beats a, 0 for a draw. 0 = Rock, 1 = Paper, 2 = Scissors.
// Winner takes two choices (0-2) and gives back 1, -1 or 0.
static int Winner(int a, int b)
// Start of the Winner method.
{
    // The same choice on both sides is a draw, so return 0.
    if (a == b) return 0;
    // If a is one step after b (counting 0, 1, 2 and back to 0, which % 3 does), a wins and 1 comes back, else -1; + 3 avoids negatives.
    return (a - b + 3) % 3 == 1 ? 1 : -1;      // each choice beats the one just before it
// End of the Winner method.
}

// Reads 1-3 and returns 0-2, or -1 if the input is not valid.
// ReadChoice takes nothing and gives back an int: 0-2, or -1 for bad input.
static int ReadChoice()
// Start of the ReadChoice method.
{
    // Read a line of text; the ? means it can be null if input has ended.
    string? line = Console.ReadLine();
    // If there is no more input (null), close the whole program.
    if (line == null) Environment.Exit(0);
    // If the text is a number from 1 to 3, give it back minus 1 (because arrays start at 0).
    if (int.TryParse(line.Trim(), out int n) && n >= 1 && n <= 3) return n - 1;
    // Anything else is not valid, so give back -1.
    return -1;
// End of the ReadChoice method.
}
