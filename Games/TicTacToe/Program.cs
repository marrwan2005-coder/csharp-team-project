// Tic-Tac-Toe - you (X) against the computer (O). Arrays, loops and methods.

// Make an array of 9 squares; each starts with its own number so the player can see what to pick.
char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
// Create a random number maker, used when the computer picks a random square.
var random = new Random();
// Remember whose turn it is; the player (X) goes first.
char turn = 'X';
// Count how many moves have been made (a game has at most 9).
int moves = 0;

// Repeat turns forever until a break ends the game.
while (true)
// Start of the main game loop.
{
    // Wipe the console so the board is drawn fresh.
    ClearScreen();
    // Print the board by calling the Draw method.
    Draw(board);
    // Check whether it is the player's turn.
    if (turn == 'X')
    // Start of the player's turn.
    {
        // Ask the player to pick a square from 1 to 9.
        Console.Write("\nYour move (1-9): ");
        // Read what the player typed; the ? means the text can be null if input has ended.
        string? line = Console.ReadLine();
        // If there is no more input (null), stop the program.
        if (line == null) return;
        // The move is bad if it is not a number, not 1-9, or that square is already taken.
        if (!int.TryParse(line.Trim(), out int cell) || cell < 1 || cell > 9 || !IsFree(board, cell - 1))
            // Go back to the top of the loop and ask again.
            continue;                               // not a free square: just ask again
        // Put X in the chosen square (cell - 1 because arrays start at 0).
        board[cell - 1] = 'X';
    // End of the player's turn.
    }
    // Otherwise it is the computer's turn.
    else
    // Start of the computer's turn.
    {
        // Ask ComputerMove for a square index and put O there.
        board[ComputerMove(board, random)] = 'O';
    // End of the computer's turn.
    }
    // Add one to the number of moves made.
    moves++;

    // Stop the loop if the one who just moved has won, or if all 9 squares are full.
    if (HasWon(board, turn) || moves == 9) break;
    // Switch turns: X becomes O, and O becomes X.
    turn = turn == 'X' ? 'O' : 'X';
// End of the main game loop.
}

// Clear the screen once more for the final board.
ClearScreen();
// Draw the final board.
Draw(board);
// If X has a full line, tell the player they won.
if (HasWon(board, 'X')) Console.WriteLine("\nYou win!");
// Otherwise, if O has a full line, say the computer won.
else if (HasWon(board, 'O')) Console.WriteLine("\nThe computer wins.");
// If nobody has a line, the game is a draw.
else Console.WriteLine("\nIt's a draw.");

// ===== methods =====

// Checks if a square is still empty (it holds neither X nor O).
// IsFree takes the board and a square index (0-8) and gives back true or false.
static bool IsFree(char[] b, int i)
// Start of the IsFree method.
{
    // The square is free when it is not X and not O.
    return b[i] != 'X' && b[i] != 'O';
// End of the IsFree method.
}

// True if `who` owns a whole row, column or diagonal.
// HasWon takes the board and a letter (X or O) and gives back true if that letter has a line.
static bool HasWon(char[] b, char who)
// Start of the HasWon method.
{
    // Make a 2D array of the 8 winning lines, each a set of 3 square indexes; first come the rows.
    int[,] lines = { { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },     // rows
                     // Next three entries in the list: the three columns.
                     { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },     // columns
                     // Last two entries: the two diagonals; "};" closes the list.
                     { 0, 4, 8 }, { 2, 4, 6 } };                // diagonals
    // Check each of the 8 winning lines, one at a time.
    for (int i = 0; i < 8; i++)
        // If all 3 squares of this line hold the letter, return true: that letter has won.
        if (b[lines[i, 0]] == who && b[lines[i, 1]] == who && b[lines[i, 2]] == who) return true;
    // No line was complete, so return false.
    return false;
// End of the HasWon method.
}

// Win if possible, else block the player, else take the centre, else any free square.
// ComputerMove takes the board and the random maker and gives back the square index to play.
static int ComputerMove(char[] b, Random random)
// Start of the ComputerMove method.
{
    // The letters to test in order: first O (to win), then X (to block the player).
    char[] order = { 'O', 'X' };                    // first look for O's win, then X's threat
    // Go through the two letters: k = 0 means O, k = 1 means X.
    for (int k = 0; k < 2; k++)
        // Go through all 9 squares (indexes 0 to 8).
        for (int i = 0; i < 9; i++)
        // Start of the loop over squares.
        {
            // Skip squares that are already taken.
            if (!IsFree(b, i)) continue;
            // Remember what is in the square so it can be put back later.
            char old = b[i];
            // Pretend the letter is placed in this square.
            b[i] = order[k];                        // try the square...
            // Check if that pretend move would make a winning line.
            bool wins = HasWon(b, order[k]);
            // Undo the pretend move by putting the old character back.
            b[i] = old;                             // ...and put it back
            // If it would win (or block the player's win), choose this square.
            if (wins) return i;
        // End of the loop over squares.
        }
    // No win or block was found: take the centre square (index 4) if it is free.
    if (IsFree(b, 4)) return 4;
    // Keep trying random squares until a free one is found.
    while (true)
    // Start of the random-pick loop.
    {
        // Pick a random square index from 0 to 8 (Next(9) never gives 9).
        int i = random.Next(9);
        // If that square is free, choose it.
        if (IsFree(b, i)) return i;
    // End of the random-pick loop.
    }
// End of the ComputerMove method.
}

// Prints the title and the 3 x 3 board with coloured marks.
// Draw takes the board array and gives nothing back (void).
static void Draw(char[] b)
// Start of the Draw method.
{
    // Print the title, who is X and who is O, and an empty line.
    Console.WriteLine("TIC-TAC-TOE   you = X, computer = O\n");
    // Go through the 3 rows of the board (r is 0, 1, 2).
    for (int r = 0; r < 3; r++)
    // Start of the loop for one row.
    {
        // Print the 3 squares of row r (indexes r*3, r*3+1, r*3+2), each coloured by Paint.
        Console.WriteLine($" {Paint(b[r * 3])} | {Paint(b[r * 3 + 1])} | {Paint(b[r * 3 + 2])}");
        // Print a divider line under the first two rows only.
        if (r < 2) Console.WriteLine("---+---+---");
    // End of the loop for one row.
    }
// End of the Draw method.
}

// X in cyan, O in yellow, free square numbers in grey.
// Paint takes one square's character and gives back that character wrapped in colour codes.
static string Paint(char c)
// Start of the Paint method.
{
    // Pick the colour code: cyan for X, yellow for O, grey for a square number.
    string color = c == 'X' ? "\e[96m" : c == 'O' ? "\e[93m" : "\e[90m";
    // Join the colour, the character and the reset code (\e[0m), and give the text back.
    return color + c + "\e[0m";
// End of the Paint method.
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
