// Memory Echo - watch a growing list of numbers, then type it back from memory. Arrays, loops, methods.

// Make a random number maker for picking the numbers.
var random = new Random();
// An array with room for up to 100 numbers.
int[] sequence = new int[100];
// The list starts empty.
int length = 0;                                 // how many numbers the list holds right now
// The best score so far starts at 0.
int best = 0;

// Print the game title.
Console.WriteLine("MEMORY ECHO");
// Explain how to play and how to start.
Console.WriteLine("Watch the numbers, then type them back with no spaces (like 3142). Press Enter to start.");
// Wait for the player to press Enter (what they type is ignored).
ReadText();

// Keep playing rounds until the array is full.
while (length < sequence.Length)
// Start of the main game loop; each pass is one round.
{
    // Put a random number 1 to 4 in the next free spot, then add 1 to length (length++).
    sequence[length++] = random.Next(1, 5);     // add one new number from 1 to 4
    // Flash the numbers on the screen, then hide them.
    Show(sequence, length);
    // Ask the player to type the numbers back.
    Console.Write("Your answer: ");
    // Check whether what the player typed is different from the right answer.
    if (ReadText() != AsText(sequence, length))
    // Start of the block that runs on a wrong answer.
    {
        // Tell the player they were wrong and show the right answer.
        Console.WriteLine($"\nWrong! It was {AsText(sequence, length)}.");
        // Leave the game loop because the game is over.
        break;
    // End of the wrong-answer block.
    }
    // The answer was right, so this length is the new best.
    best = length;
    // Tell the player they got it right.
    Console.WriteLine("Correct!");
    // Pause 600 milliseconds before the next round.
    Thread.Sleep(600);
// End of the main game loop.
}
// Print how many numbers in a row the player remembered.
Console.WriteLine($"You remembered {best} numbers in a row.");

// ===== methods =====

// Flashes the numbers one by one, each in its own color, then hides them.
// Method that takes the numbers array and how many to show, and gives back nothing (void).
static void Show(int[] seq, int length)
// Start of the Show method.
{
    // Color codes for numbers 1 to 4; spot 0 is empty because the numbers start at 1.
    string[] colors = { "", "\e[91m", "\e[92m", "\e[94m", "\e[93m" };   // colors for 1, 2, 3, 4
    // Clear the screen before showing the numbers.
    ClearScreen();
    // Print the round number and tell the player to watch.
    Console.WriteLine($"Round {length}: watch...\n");
    // Loop over every number in the list so far.
    for (int i = 0; i < length; i++)
    // Start of the loop that shows each number.
    {
        // Print a space, then the number in its own color, then reset the color.
        Console.Write($" {colors[seq[i]]}{seq[i]}\e[0m");
        // Wait 700 milliseconds before showing the next number.
        Thread.Sleep(700);
    // End of the loop that shows each number.
    }
    // Wait 800 more milliseconds so the player can look at the whole list.
    Thread.Sleep(800);
    // Clear the screen to hide the numbers.
    ClearScreen();
    // Tell the player it is their turn to type.
    Console.WriteLine($"Round {length}: your turn.\n");
// End of the Show method.
}

// Joins the first `length` numbers into text, like 3142.
// Method that takes the numbers array and how many to use, and gives back the numbers as text.
static string AsText(int[] seq, int length)
// Start of the AsText method.
{
    // Start with empty text.
    string text = "";
    // Loop over the numbers and stick each one onto the end of the text.
    for (int i = 0; i < length; i++) text += seq[i];
    // Give back the finished text.
    return text;
// End of the AsText method.
}

// Reads one line the player types and cleans it up.
// Method that takes nothing and gives back the typed line without extra spaces.
static string ReadText()
// Start of the ReadText method.
{
    // Read the line; the ? means it can be null if input has ended.
    string? line = Console.ReadLine();
    // If there is no more input at all, close the program.
    if (line == null) Environment.Exit(0);
    // Give back the line with spaces cut off the start and end.
    return line.Trim();
// End of the ReadText method.
}

// Wipes the screen so the numbers disappear.
// Method that takes nothing and gives back nothing (void).
static void ClearScreen()
// Start of the ClearScreen method.
{
    // Only clear when output goes to a real console window, not to a file.
    if (!Console.IsOutputRedirected) Console.Clear();
// End of the ClearScreen method.
}
