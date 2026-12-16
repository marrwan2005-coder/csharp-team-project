// Tetris - left/right move, up or X rotate, down soft-drop, Space hard-drop, Esc quit.
// Lets us use StringBuilder, a tool for building long text quickly.
using System.Text;

// Makes two fixed numbers (constants) for the board size: W is the width, H is the height.
const int W = 10, H = 20;                          // the board: 10 columns, 20 rows
// An array of rewards: points[n] is the score for clearing n lines at once.
int[] points = { 0, 100, 300, 500, 800 };          // score for clearing 0, 1, 2, 3, 4 lines at once

// Creates a random number maker, used to pick the pieces.
var random = new Random();
// Creates the board as a 2D array of H rows and W columns, all starting at 0 (empty).
int[,] board = new int[H, W];                      // 0 = empty, 1-7 = a locked block (the number is its color)
// Starts the score and the count of cleared lines at 0.
int score = 0, lines = 0;

// Picks a random piece number from 0 to 6 for the first falling piece.
int current = random.Next(7);                      // which of the 7 pieces is falling
// Picks a random piece number for the piece that comes after it.
int next = random.Next(7);                         // which one comes after it
// Calls Spawn to get the piece's grid (shape) and its starting column (px).
(int[,] shape, int px) = Spawn(current);           // the falling piece's grid and its column
// Starts the piece at row 0, the top of the board.
int py = 0;                                        // its row (0 = top)

// Lets the console show special characters like the block "██".
Console.OutputEncoding = Encoding.UTF8;
// Hides the blinking text cursor so the screen looks clean.
Console.CursorVisible = false;
// Wipes the console window blank before the game starts.
Console.Clear();

// true while the game is going; setting it to false ends the main loop.
bool running = true;
// true when the screen needs to be drawn again.
bool redraw = true;
// Remembers the time the piece last fell one row.
var lastDrop = DateTime.Now;

// The main game loop: repeats again and again while running is true.
while (running)
// Start of the main game loop.
{
    // Works out the level: one level up for every 10 lines, starting at level 1.
    int level = lines / 10 + 1;
    // Works out how many milliseconds to wait between falls, but never less than 80.
    int dropMs = Math.Max(80, 600 - (level - 1) * 50);   // higher level = faster fall

    // Checks if a key has been pressed, so the game does not stop and wait for one.
    if (Console.KeyAvailable)
    // Start of the block that handles the pressed key.
    {
        // Reads the pressed key without showing it on the screen.
        var key = Console.ReadKey(true).Key;
        // If the key is Escape, leaves the main loop right away.
        if (key == ConsoleKey.Escape) break;
        // Left arrow: moves the piece one column left if nothing is in the way.
        else if (key == ConsoleKey.LeftArrow && !Collides(board, shape, px - 1, py)) px--;
        // Right arrow: moves the piece one column right if nothing is in the way.
        else if (key == ConsoleKey.RightArrow && !Collides(board, shape, px + 1, py)) px++;
        // Down arrow: moves the piece one row down if it can, and restarts the fall timer.
        else if (key == ConsoleKey.DownArrow && !Collides(board, shape, px, py + 1)) { py++; lastDrop = DateTime.Now; }
        // Up arrow or X: tries to rotate the piece (ref lets TryRotate change px).
        else if (key == ConsoleKey.UpArrow || key == ConsoleKey.X) shape = TryRotate(board, shape, ref px, py);
        // Space bar: the hard drop.
        else if (key == ConsoleKey.Spacebar)
        // Start of the hard-drop block.
        {
            // Keeps moving the piece down one row until the next row would hit something.
            while (!Collides(board, shape, px, py + 1)) py++;   // slide all the way down
            // Sets the fall timer to the oldest possible time so the piece locks right away.
            lastDrop = DateTime.MinValue;                       // lock it on the very next step
        // End of the hard-drop block.
        }
        // A key changed something, so the screen must be drawn again.
        redraw = true;
    // End of the key-handling block.
    }

    // Checks if enough time has passed since the last fall.
    if ((DateTime.Now - lastDrop).TotalMilliseconds >= dropMs)
    // Start of the block that makes the piece fall.
    {
        // Restarts the fall timer from now.
        lastDrop = DateTime.Now;
        // Checks if the row below is free for the piece.
        if (!Collides(board, shape, px, py + 1))
        // Start of the block for when the piece can fall.
        {
            // Moves the piece down one row.
            py++;                                               // fall one row
        // End of the block for when the piece can fall.
        }
        // Otherwise the piece cannot fall any more, so it has landed.
        else
        // Start of the block for when the piece has landed.
        {
            // Copies the piece into the board with color number piece + 1 (because 0 means empty).
            Lock(board, shape, px, py, current + 1);            // it landed: stamp it into the board
            // Removes any full rows and saves how many were removed.
            int cleared = ClearLines(board);
            // Adds the removed rows to the total line count.
            lines += cleared;
            // Adds points for the cleared rows, multiplied by the level.
            score += points[cleared] * level;
            // The "next" piece now becomes the falling piece.
            current = next;
            // Picks a new random piece to be the next one.
            next = random.Next(7);
            // Gets the new piece's grid and its starting column.
            (shape, px) = Spawn(current);
            // Puts the new piece at the top row.
            py = 0;
            // If the new piece already overlaps something, there is no room, so the game ends.
            if (Collides(board, shape, px, py)) running = false;  // no room for the new piece: game over
        // End of the block for when the piece has landed.
        }
        // The piece moved or landed, so the screen must be drawn again.
        redraw = true;
    // End of the falling block.
    }

    // If something changed, draws the whole screen and then clears the redraw flag.
    if (redraw) { Draw(board, shape, px, py, current, next, score, lines, level); redraw = false; }
    // Pauses for 10 milliseconds so the loop does not use all the computer's power.
    Thread.Sleep(10);
// End of the main game loop.
}

// Moves the cursor below the board so the message appears under it.
Console.SetCursorPosition(0, H + 3);
// Shows the text cursor again.
Console.CursorVisible = true;
// Prints the final score and line count.
Console.WriteLine($"Game over! Score: {score}   Lines: {lines}");
// Tells the player how to close the game.
Console.WriteLine("Press any key to exit...");
// Waits for a key press, but only when a real keyboard is attached.
if (!Console.IsInputRedirected) Console.ReadKey(true);

// ===== methods =====

// Turns piece number 0-6 into a small grid: 1 = a block, 0 = empty.
// MakeShape takes a piece number p (0-6) and gives back its grid as a 2D int array.
static int[,] MakeShape(int p)
// Start of the MakeShape method.
{
    // An array of text patterns, one per piece: X is a block, . is empty, read row by row.
    string[] pieces =
    // Start of the list of piece patterns.
    {
        // Piece 0, the I piece: 16 characters, so a 4 by 4 grid.
        "....XXXX........",   // I (4x4)
        // Piece 1, the O piece: 4 characters, so a 2 by 2 grid.
        "XXXX",                // O (2x2)
        // Piece 2, the T piece: 9 characters, so a 3 by 3 grid.
        ".X.XXX...",           // T (3x3)
        // Piece 3, the S piece, in a 3 by 3 grid.
        ".XXXX....",           // S
        // Piece 4, the Z piece, in a 3 by 3 grid.
        "XX..XX...",           // Z
        // Piece 5, the J piece, in a 3 by 3 grid.
        "X..XXX...",           // J
        // Piece 6, the L piece, in a 3 by 3 grid.
        "..XXXX...",           // L
    // End of the list of piece patterns.
    };
    // Picks the pattern text for piece number p.
    string text = pieces[p];
    // Works out the side length of the square grid from the length of the text.
    int n = (int)Math.Sqrt(text.Length);           // 16 -> 4, 9 -> 3, 4 -> 2
    // Creates an empty n by n grid full of zeros.
    int[,] s = new int[n, n];
    // Loops over every character in the pattern text.
    for (int i = 0; i < text.Length; i++)
        // Puts 1 where the character is X, else 0 (i / n is the row, i % n is the column).
        s[i / n, i % n] = text[i] == 'X' ? 1 : 0;
    // Gives the finished grid back to the caller.
    return s;
// End of the MakeShape method.
}

// A brand-new piece: its grid plus the column that centers it at the top.
// Spawn takes a piece number and gives back two things: the piece's grid and its starting column.
static (int[,], int) Spawn(int p)
// Start of the Spawn method.
{
    // Builds the grid for piece number p.
    int[,] s = MakeShape(p);
    // Returns the grid and the column that centers it: (board width - piece width) / 2.
    return (s, (W - s.GetLength(0)) / 2);
// End of the Spawn method.
}

// Would this piece overlap a wall, the floor, or a locked block if its corner were at (px, py)?
// Collides takes the board, a piece grid and a position, and gives back true if they overlap.
static bool Collides(int[,] board, int[,] shape, int px, int py)
// Start of the Collides method.
{
    // n is the side length of the piece grid.
    int n = shape.GetLength(0);
    // Loops over every row of the piece grid.
    for (int y = 0; y < n; y++)
    // Start of the row loop.
    {
        // Loops over every column of the piece grid.
        for (int x = 0; x < n; x++)
        // Start of the column loop.
        {
            // Skips empty cells of the piece, because only blocks can hit things.
            if (shape[y, x] == 0) continue;
            // Works out where this block would be on the board: column bx and row by.
            int bx = px + x, by = py + y;
            // If the block is past the left wall, the right wall or the floor, it collides.
            if (bx < 0 || bx >= W || by >= H) return true;
            // If that board cell already holds a locked block, it collides.
            if (board[by, bx] != 0) return true;
        // End of the column loop.
        }
    // End of the row loop.
    }
    // No block hit anything, so there is no collision.
    return false;
// End of the Collides method.
}

// Spins the grid 90 degrees clockwise: the cell at row y, column x moves to row x, column n-1-y.
// Rotate takes a piece grid and gives back a new grid turned a quarter turn clockwise.
static int[,] Rotate(int[,] shape)
// Start of the Rotate method.
{
    // n is the side length of the grid.
    int n = shape.GetLength(0);
    // Creates a new empty n by n grid to hold the turned piece.
    int[,] r = new int[n, n];
    // Loops over every row of the old grid.
    for (int y = 0; y < n; y++)
        // Loops over every column of the old grid.
        for (int x = 0; x < n; x++)
            // Copies each cell to its turned place in the new grid (n - 1 because indexes start at 0).
            r[x, n - 1 - y] = shape[y, x];
    // Gives back the turned grid.
    return r;
// End of the Rotate method.
}

// Rotates if there is room. If the spin hits a wall, try nudging the piece sideways ("wall kick").
// TryRotate takes the board, piece, column (by ref, so it can change) and row; gives back a grid.
static int[,] TryRotate(int[,] board, int[,] shape, ref int px, int py)
// Start of the TryRotate method.
{
    // Makes the turned version of the piece.
    int[,] r = Rotate(shape);
    // The sideways nudges to try: none, 1 left, 1 right, 2 left, 2 right.
    int[] kicks = { 0, -1, 1, -2, 2 };
    // Loops over each nudge in order.
    for (int i = 0; i < kicks.Length; i++)
    // Start of the loop over nudges.
    {
        // Checks if the turned piece fits when moved by this nudge.
        if (!Collides(board, r, px + kicks[i], py))
        // Start of the block for when it fits.
        {
            // Moves the piece's column by the nudge; this changes px for the caller too.
            px += kicks[i];
            // Gives back the turned grid.
            return r;
        // End of the block for when it fits.
        }
    // End of the loop over nudges.
    }
    // No nudge worked, so gives back the old, unturned grid.
    return shape;                                  // no room at all: stay as we were
// End of the TryRotate method.
}

// Copies the landed piece into the board so it becomes part of the stack.
// Lock takes the board, the piece, its position and a color number; it gives back nothing (void).
static void Lock(int[,] board, int[,] shape, int px, int py, int color)
// Start of the Lock method.
{
    // n is the side length of the piece grid.
    int n = shape.GetLength(0);
    // Loops over every row of the piece grid.
    for (int y = 0; y < n; y++)
        // Loops over every column of the piece grid.
        for (int x = 0; x < n; x++)
            // Where the piece has a block, writes its color number into the board.
            if (shape[y, x] == 1) board[py + y, px + x] = color;
// End of the Lock method.
}

// Removes every full row, drops everything above it down, and returns how many rows were removed.
// ClearLines takes the board and gives back the number of full rows it removed.
static int ClearLines(int[,] board)
// Start of the ClearLines method.
{
    // Counts how many rows get removed, starting at 0.
    int cleared = 0;
    // Loops over the rows from the bottom (H - 1, since rows start at 0) up to the top (0).
    for (int y = H - 1; y >= 0; y--)
    // Start of the row loop.
    {
        // Starts by assuming this row is full.
        bool full = true;
        // Loops over every column in this row.
        for (int x = 0; x < W; x++)
            // If any cell is empty (0), the row is not full.
            if (board[y, x] == 0) full = false;

        // If the row is full, it must be removed.
        if (full)
        // Start of the block that removes the full row.
        {
            // Loops from this row up to row 1, so each row gets the row above it.
            for (int row = y; row > 0; row--)
                // Loops over every column of that row.
                for (int x = 0; x < W; x++)
                    // Copies the cell from the row above into this row.
                    board[row, x] = board[row - 1, x];
            // Empties the top row, because nothing is above it to fall in.
            for (int x = 0; x < W; x++) board[0, x] = 0;
            // Adds one to the count of removed rows.
            cleared++;
            // Adds 1 to y so that, after the loop's y--, the same row is checked again.
            y++;                                   // look at this row again: new blocks just fell into it
        // End of the block that removes the full row.
        }
    // End of the row loop.
    }
    // Gives back how many rows were removed.
    return cleared;
// End of the ClearLines method.
}

// Builds the whole screen as one string (colored with ANSI codes) and prints it in one go.
// Draw takes the board, the falling piece, its position, the next piece and the stats; gives back nothing.
static void Draw(int[,] board, int[,] shape, int px, int py, int current, int next, int score, int lines, int level)
// Start of the Draw method.
{
    // ANSI color codes, one per color number; index 0 is empty text because 0 means no block.
    string[] colors = { "", "\e[96m", "\e[93m", "\e[95m", "\e[92m", "\e[91m", "\e[94m", "\e[33m" };
    // Two fixed texts: a gray wall block, and the code that turns colors off again.
    const string Wall = "\e[90m██\e[0m", Reset = "\e[0m";

    // Makes a copy of the board to draw the falling piece on.
    int[,] view = (int[,])board.Clone();           // a copy, so the falling piece is drawn but not saved
    // n is the side length of the falling piece grid.
    int n = shape.GetLength(0);
    // Loops over every row of the piece grid.
    for (int y = 0; y < n; y++)
        // Loops over every column of the piece grid.
        for (int x = 0; x < n; x++)
            // Where the piece has a block, puts its color number into the copy.
            if (shape[y, x] == 1) view[py + y, px + x] = current + 1;

    // An array of text lines for the info panel; H + 2 because of the top and bottom walls.
    string[] panel = new string[H + 2];            // the text on the right side, one entry per screen row
    // Fills every panel line with empty text so none of them is null.
    for (int i = 0; i < panel.Length; i++) panel[i] = "";
    // Panel row 1: the game title in bright cyan.
    panel[1] = "\e[96mTETRIS\e[0m";
    // Panel row 3: the score, padded with spaces to 20 characters to wipe out old text.
    panel[3] = $"Score: {score}".PadRight(20);
    // Panel row 4: the number of cleared lines.
    panel[4] = $"Lines: {lines}".PadRight(20);
    // Panel row 5: the current level.
    panel[5] = $"Level: {level}".PadRight(20);
    // Panel row 7: the label for the next piece.
    panel[7] = "Next:";
    // Builds the grid of the next piece so it can be shown.
    int[,] preview = MakeShape(next);
    // Loops over 4 preview rows, because the biggest piece is 4 by 4.
    for (int y = 0; y < 4; y++)
    // Start of the preview row loop.
    {
        // Starts this preview row as empty text.
        string row = "";
        // Loops over 4 preview columns.
        for (int x = 0; x < 4; x++)
        // Start of the preview column loop.
        {
            // true if this cell is inside the piece grid and holds a block.
            bool filled = y < preview.GetLength(0) && x < preview.GetLength(0) && preview[y, x] == 1;
            // Adds a colored block for a filled cell, or two spaces for an empty one.
            row += filled ? colors[next + 1] + "██" + Reset : "  ";
        // End of the preview column loop.
        }
        // Puts this preview row into the panel, starting at panel row 8.
        panel[8 + y] = row;
    // End of the preview row loop.
    }
    // Panel row 13: help text for moving.
    panel[13] = "← →   move";
    // Panel row 14: help text for rotating.
    panel[14] = "↑ / X  rotate";
    // Panel row 15: help text for the soft drop.
    panel[15] = "↓      soft drop";
    // Panel row 16: help text for the hard drop.
    panel[16] = "Space  hard drop";
    // Panel row 17: help text for quitting.
    panel[17] = "Esc    quit";

    // Creates a StringBuilder to collect the whole screen as one piece of text.
    var sb = new StringBuilder();
    // Adds the top-left corner wall block.
    sb.Append(Wall);
    // Adds one wall block for each column to make the top wall.
    for (int x = 0; x < W; x++) sb.Append(Wall);
    // Adds the top-right corner, three spaces and panel line 0, then ends the line.
    sb.Append(Wall).Append("   ").AppendLine(panel[0]);
    // Loops over every row of the board.
    for (int y = 0; y < H; y++)
    // Start of the board row loop.
    {
        // Adds the left wall block for this row.
        sb.Append(Wall);
        // Loops over every column in this row.
        for (int x = 0; x < W; x++)
            // Adds a gray dot for an empty cell, or a colored block for a filled one.
            sb.Append(view[y, x] == 0 ? "\e[90m· \e[0m" : colors[view[y, x]] + "██" + Reset);
        // Adds the right wall, three spaces and the panel line for this row, then ends the line.
        sb.Append(Wall).Append("   ").AppendLine(panel[y + 1]);
    // End of the board row loop.
    }
    // Adds the bottom-left corner wall block.
    sb.Append(Wall);
    // Adds one wall block for each column to make the bottom wall.
    for (int x = 0; x < W; x++) sb.Append(Wall);
    // Adds the bottom-right corner, three spaces and the last panel line.
    sb.Append(Wall).Append("   ").Append(panel[H + 1]);

    // Moves the cursor to the top-left corner so the new screen covers the old one.
    Console.SetCursorPosition(0, 0);
    // Prints the whole screen at once, which avoids flicker.
    Console.Write(sb.ToString());
// End of the Draw method.
}
