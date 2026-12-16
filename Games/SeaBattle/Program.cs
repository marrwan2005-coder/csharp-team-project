// Sea Battle - find and sink the computer's hidden ships before you run out of shots. 2D arrays, loops, methods.

// Fixed numbers (constants): the board is 8 x 8 and the player gets 35 shots.
const int N = 8, Shots = 35;
// An array with the length of each ship to hide: one of 4, two of 3 and one of 2.
int[] shipSizes = { 4, 3, 3, 2 };
// Create a random number maker, used to place the ships.
var random = new Random();

// A hidden 8 x 8 grid of true/false values: true means a ship part is in that cell.
bool[,] ship = new bool[N, N];          // true where a part of a ship is hidden
// An 8 x 8 grid of characters: the board the player is allowed to see.
char[,] view = new char[N, N];          // what you see: '.' unknown, 'o' miss, 'X' hit
// Loop over every row number, from 0 to 7.
for (int r = 0; r < N; r++)
    // For each column in this row, mark the cell '.' (not shot yet).
    for (int c = 0; c < N; c++) view[r, c] = '.';
// For each ship size in the array, hide a ship of that size on the hidden grid.
for (int i = 0; i < shipSizes.Length; i++) PlaceShip(ship, shipSizes[i], random);

// Start the count of ship parts still to be hit at zero.
int left = 0;                           // ship parts not hit yet
// Add up all the ship sizes (4 + 3 + 3 + 2 = 12) to get the total number of ship parts.
for (int i = 0; i < shipSizes.Length; i++) left += shipSizes[i];
// The player starts with all 35 shots.
int shots = Shots;
// The first message tells the player how to shoot.
string message = "Shoot by typing a letter and a number, like B5.";

// Keep playing while there are shots left and ship parts still hidden.
while (shots > 0 && left > 0)
// Start of the main game loop.
{
    // Wipe the console so the board is drawn fresh.
    ClearScreen();
    // Print the board the player can see.
    Draw(view);
    // Show how many shots and how many ship parts are left.
    Console.WriteLine($"\nShots left: {shots}   Ship parts left: {left}");
    // Show the current message (a hit, a miss or a hint).
    Console.WriteLine(message);
    // Ask the player for a square to shoot at.
    Console.Write("Target: ");
    // Read what the player typed; the ? means the text can be null if input has ended.
    string? line = Console.ReadLine();
    // If there is no more input (null), stop the program.
    if (line == null) return;
    // Turn the text (spaces at both ends cut off, letters made capital) into a row and column; ! means "if that fails".
    if (!ParseTarget(line.Trim().ToUpper(), out int row, out int col))
    // Start of the block for a target that is not on the board.
    {
        // Set a message explaining what to type.
        message = "Use a letter A-H and a number 1-8, like C3.";
        // Skip the rest of this turn and ask again.
        continue;
    // End of the bad-target block.
    }
    // If this square was already shot, say so and ask again without using up a shot.
    if (view[row, col] != '.') { message = "You already shot there."; continue; }
    // Use up one shot.
    shots--;
    // If a ship part is there: mark it X, take one off the parts left, and say HIT.
    if (ship[row, col]) { view[row, col] = 'X'; left--; message = "HIT!"; }
    // Otherwise mark the square 'o' for a miss and say Miss.
    else { view[row, col] = 'o'; message = "Miss."; }
// End of the main game loop.
}

// After the game ends, go through every row of the board.
for (int r = 0; r < N; r++)               // uncover the ship parts you never found
    // And through every column in that row.
    for (int c = 0; c < N; c++)
        // If a ship part is there that was never shot, show it as 'S'.
        if (ship[r, c] && view[r, c] == '.') view[r, c] = 'S';
// Clear the screen for the final board.
ClearScreen();
// Draw the final board.
Draw(view);
// If no ship parts are left the player won; otherwise the shots ran out.
Console.WriteLine(left == 0 ? "\nYou sank the whole fleet!" : "\nOut of shots. S marks the ship parts you missed.");

// ===== methods =====

// Tries random spots until the whole ship fits on open water, then marks it.
// PlaceShip takes the hidden grid, a ship length and the random maker; it gives nothing back.
static void PlaceShip(bool[,] ship, int size, Random random)
// Start of the PlaceShip method.
{
    // Keep trying new random spots until the ship fits.
    while (true)
    // Start of the try-again loop.
    {
        // Flip a coin: true means the ship lies across, false means it goes down.
        bool across = random.Next(2) == 0;
        // Pick a start row; a downward ship needs room below it, so its row is at most N - size.
        int r = random.Next(across ? N : N - size + 1);
        // Pick a start column; an across ship needs room to its right, so its column is at most N - size.
        int c = random.Next(across ? N - size + 1 : N);
        // Assume the spot is free until a ship part is found there.
        bool free = true;
        // Look at each cell the ship would cover (k goes from 0 up to size - 1).
        for (int k = 0; k < size; k++)
            // If that cell already holds a ship part, the spot is not free.
            if (ship[across ? r : r + k, across ? c + k : c]) free = false;
        // If the spot is not free, go back to the top of the loop and try another spot.
        if (!free) continue;
        // The spot is free: go through each cell the ship covers again.
        for (int k = 0; k < size; k++)
            // Mark the cell as a ship part (across moves along the columns, down moves along the rows).
            ship[across ? r : r + k, across ? c + k : c] = true;
        // The ship is placed, so leave the method.
        return;
    // End of the try-again loop.
    }
// End of the PlaceShip method.
}

// Turns text like "B5" into row 1, column 4. Returns false if it is not a square on the board.
// ParseTarget takes the text and gives back true or false, plus a row and a column through "out".
static bool ParseTarget(string text, out int row, out int col)
// Start of the ParseTarget method.
{
    // Give row a starting value; every out value must be set before the method returns.
    row = -1;
    // Give col a starting value too.
    col = -1;
    // A target must be exactly 2 characters, like B5; anything else is not valid.
    if (text.Length != 2) return false;
    // Turn the letter into a row number: 'A' - 'A' is 0, 'B' - 'A' is 1, and so on.
    row = text[0] - 'A';
    // Turn the digit into a column number: '1' - '1' is 0, because arrays start at 0.
    col = text[1] - '1';
    // Give back true only if both the row and the column are inside the 8 x 8 board.
    return row >= 0 && row < N && col >= 0 && col < N;
// End of the ParseTarget method.
}

// Prints the title, the column numbers and every row of the visible board in colour.
// Draw takes the visible board and gives nothing back (void).
static void Draw(char[,] view)
// Start of the Draw method.
{
    // Print the game title followed by an empty line.
    Console.WriteLine("SEA BATTLE\n");
    // Print the column numbers along the top.
    Console.WriteLine("   1 2 3 4 5 6 7 8");
    // Go through every row of the board.
    for (int r = 0; r < N; r++)
    // Start of the loop for one row.
    {
        // Print the row letter: 'A' + 0 is A, 'A' + 1 is B, and so on.
        Console.Write($" {(char)('A' + r)}");
        // Go through every column in this row.
        for (int c = 0; c < N; c++)
        // Start of the loop for one cell.
        {
            // Get the character stored in this cell.
            char ch = view[r, c];
            // Pick a colour: red for a hit (X), blue for a miss (o), yellow for S, grey for anything else.
            string color = ch == 'X' ? "\e[91m" : ch == 'o' ? "\e[94m" : ch == 'S' ? "\e[93m" : "\e[90m";
            // Print the cell in its colour, then switch the colour back with \e[0m.
            Console.Write($" {color}{ch}\e[0m");
        // End of the loop for one cell.
        }
        // Move to the next line once the row is finished.
        Console.WriteLine();
    // End of the loop for one row.
    }
// End of the Draw method.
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
