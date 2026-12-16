// Four in a Row - two players drop discs; the first to line up four wins. 2D arrays, loops, methods.

// Make two fixed numbers (constants): the board has 6 rows and 7 columns.
const int Rows = 6, Cols = 7;
// Create a 2D array of characters with one cell for every spot on the board.
char[,] grid = new char[Rows, Cols];
// Loop over every row number, from 0 up to 5.
for (int r = 0; r < Rows; r++)
    // For each column in this row, put '.' in the cell to mean "empty".
    for (int c = 0; c < Cols; c++) grid[r, c] = '.';

// Remember whose turn it is: 'R' means Red, and Red goes first.
char player = 'R';
// Count how many discs have been dropped so far.
int turns = 0;
// Hold a short message (like a warning) to show under the board; empty at the start.
string message = "";

// Repeat one turn after another forever, until a break ends the game.
while (true)
// Start of the main game loop.
{
    // Wipe the console so the board is drawn fresh.
    ClearScreen();
    // Print the board by calling the Draw method.
    Draw(grid);
    // Show the current message (it may be empty).
    Console.WriteLine(message);
    // Ask the current player, shown by coloured name, to pick a column.
    Console.Write($"\nPlayer {Name(player)}, choose a column (1-7): ");
    // Read what the player typed; the ? means the text can be null if input has ended.
    string? line = Console.ReadLine();
    // If there is no more input (null), stop the program.
    if (line == null) return;
    // If the text is not a whole number, or is smaller than 1 or bigger than 7, it is not valid.
    if (!int.TryParse(line.Trim(), out int col) || col < 1 || col > Cols)
    // Start of the block that handles a bad column choice.
    {
        // Set a message telling the player what to type.
        message = "Type a number from 1 to 7.";
        // Skip the rest of this turn and go back to the top of the loop.
        continue;
    // End of the bad-choice block.
    }
    // Drop the disc (col - 1 because arrays start at 0) and keep the row where it landed.
    int row = Drop(grid, col - 1, player);
    // A row of -1 means the column is full: set a message and ask again.
    if (row < 0) { message = "That column is full."; continue; }
    // The move worked, so clear any old message.
    message = "";
    // Add one to the number of discs played.
    turns++;

    // Check if the disc just dropped makes four in a row for this player.
    if (Wins(grid, row, col - 1, player))
    // Start of the block that runs when the player has won.
    {
        // Clear the screen before showing the final board.
        ClearScreen();
        // Draw the board one last time.
        Draw(grid);
        // Announce the winner by name.
        Console.WriteLine($"\n{Name(player)} wins!");
        // Leave the while loop, which ends the game.
        break;
    // End of the win block.
    }
    // If every cell is used (6 x 7 = 42 discs), nobody can move any more.
    if (turns == Rows * Cols)
    // Start of the block for a full board.
    {
        // Clear the screen before showing the final board.
        ClearScreen();
        // Draw the full board.
        Draw(grid);
        // Tell the players the game is a draw.
        Console.WriteLine("\nThe board is full: it's a draw.");
        // Leave the while loop, which ends the game.
        break;
    // End of the full-board block.
    }
    // Switch turns: if it was Red it becomes Yellow, otherwise it becomes Red.
    player = player == 'R' ? 'Y' : 'R';
// End of the main game loop.
}

// ===== methods =====

// Puts the disc in the lowest empty cell of the column. Returns its row, or -1 if the column is full.
// Drop takes the board, a column index (0-6) and the player's letter, and gives back a row number.
static int Drop(char[,] g, int col, char who)
// Start of the Drop method.
{
    // Go through the rows from the bottom (row 5) up to the top (row 0).
    for (int r = Rows - 1; r >= 0; r--)
        // If this cell is empty, put the player's disc there and return its row number.
        if (g[r, col] == '.') { g[r, col] = who; return r; }
    // No empty cell was found, so return -1 to say the column is full.
    return -1;
// End of the Drop method.
}

// Checks the four lines through the new disc: across, down, and both diagonals.
// Wins takes the board, the new disc's row and column, and the player; it gives back true or false.
static bool Wins(char[,] g, int row, int col, char who)
// Start of the Wins method.
{
    // Row steps for the 4 directions: across, down, diagonal down-right, diagonal down-left.
    int[] dr = { 0, 1, 1, 1 };
    // Column steps for the same 4 directions (same positions as in dr).
    int[] dc = { 1, 0, 1, -1 };
    // Try each of the 4 directions, one at a time (d is 0, 1, 2, 3).
    for (int d = 0; d < 4; d++)
    // Start of the loop over directions.
    {
        // Count the new disc (1) plus matching discs going forward and going backward in this direction.
        int count = 1 + Count(g, row, col, dr[d], dc[d], who) + Count(g, row, col, -dr[d], -dc[d], who);
        // Four or more in one line is a win, so return true right away.
        if (count >= 4) return true;
    // End of the loop over directions.
    }
    // No direction had four in a line, so return false: not a win.
    return false;
// End of the Wins method.
}

// Counts matching discs in one direction, starting next to (row, col).
// Count takes the board, a start cell, a step (dr, dc) and the player; it gives back how many match.
static int Count(char[,] g, int row, int col, int dr, int dc, char who)
// Start of the Count method.
{
    // Start the number of matching discs at zero.
    int n = 0;
    // Take one step in the direction to reach the first cell to look at.
    int r = row + dr, c = col + dc;
    // Keep going while the cell is still on the board and holds this player's disc.
    while (r >= 0 && r < Rows && c >= 0 && c < Cols && g[r, c] == who)
    // Start of the counting loop.
    {
        // Add one for this matching disc.
        n++;
        // Step to the next row in the same direction.
        r += dr;
        // Step to the next column in the same direction.
        c += dc;
    // End of the counting loop.
    }
    // Give back how many matching discs were found in a row.
    return n;
// End of the Count method.
}

// Turns a player's letter into a coloured name for printing.
// Name takes 'R' or 'Y' and gives back a string holding the player's coloured name.
static string Name(char who)
// Start of the Name method.
{
    // Return "Red" in red for 'R', otherwise "Yellow" in yellow; \e[0m switches the colour back.
    return who == 'R' ? "\e[91mRed\e[0m" : "\e[93mYellow\e[0m";
// End of the Name method.
}

// Prints the whole board with coloured discs and the column numbers under it.
// Draw takes the board array and gives nothing back (void).
static void Draw(char[,] g)
// Start of the Draw method.
{
    // Print the game title followed by an empty line (\n).
    Console.WriteLine("FOUR IN A ROW\n");
    // Go through every row from top to bottom.
    for (int r = 0; r < Rows; r++)
    // Start of the loop for one row.
    {
        // Print the left wall of the board.
        Console.Write("|");
        // Go through every column in this row.
        for (int c = 0; c < Cols; c++)
            // Print a red O for 'R', a yellow O for 'Y', or a dot for an empty cell.
            Console.Write(g[r, c] == 'R' ? " \e[91mO\e[0m" : g[r, c] == 'Y' ? " \e[93mO\e[0m" : " .");
        // Print the right wall and move to the next line.
        Console.WriteLine(" |");
    // End of the loop for one row.
    }
    // Print the bottom edge of the board.
    Console.WriteLine("+---------------+");
    // Print the column numbers so the players know what to type.
    Console.WriteLine("  1 2 3 4 5 6 7");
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
