// Minefield - open every safe square without hitting a mine. Arrows move, Space opens, F flags, Esc quits.

// Makes three fixed numbers: the field is W columns by H rows, with Mines mines hidden in it.
const int W = 9, H = 9, Mines = 10;
// Creates a random number maker, used to hide the mines.
var random = new Random();
// A 2D array of true/false values: true where a mine is hidden.
bool[,] mine = new bool[H, W];
// A 2D array of true/false values: true where a square has been opened.
bool[,] open = new bool[H, W];
// A 2D array of true/false values: true where the player put a flag.
bool[,] flag = new bool[H, W];
// Stays false until the first square is opened.
bool started = false;                  // mines are placed on your first move, so it is always safe
// Starts the cursor in the middle of the field.
int cr = H / 2, cc = W / 2;            // cursor row and column
// Becomes true when the player opens a mine.
bool lost = false;

// Hides the blinking text cursor so the screen looks clean.
Console.CursorVisible = false;
// Wipes the console window blank before the game starts.
Console.Clear();
// The main game loop: it runs until a break statement stops it.
while (true)
// Start of the main game loop.
{
    // Draws the field with the cursor.
    Draw(mine, open, flag, cr, cc, lost);
    // Stops the loop if a mine was hit or every safe square is open.
    if (lost || OpenCount(open) == W * H - Mines) break;

    // Waits for a key press and reads which key it was, without showing it.
    ConsoleKey key = Console.ReadKey(true).Key;
    // Escape leaves the game loop.
    if (key == ConsoleKey.Escape) break;
    // Up arrow moves the cursor up one row, if it is not already on the top row.
    if (key == ConsoleKey.UpArrow && cr > 0) cr--;
    // Down arrow moves the cursor down one row; H - 1 is the last row because rows start at 0.
    if (key == ConsoleKey.DownArrow && cr < H - 1) cr++;
    // Left arrow moves the cursor left one column, if it is not already on the first column.
    if (key == ConsoleKey.LeftArrow && cc > 0) cc--;
    // Right arrow moves the cursor right one column, if it is not already on the last column.
    if (key == ConsoleKey.RightArrow && cc < W - 1) cc++;
    // F puts a flag on a closed square, or takes it off again (! flips true and false).
    if (key == ConsoleKey.F && !open[cr, cc]) flag[cr, cc] = !flag[cr, cc];
    // Space or Enter opens the square under the cursor, but not if it has a flag.
    if ((key == ConsoleKey.Spacebar || key == ConsoleKey.Enter) && !flag[cr, cc])
    // Start of the block that opens a square.
    {
        // On the very first open, hides the mines (never under the cursor) and remembers it started.
        if (!started) { PlaceMines(mine, cr, cc, random); started = true; }
        // If the square holds a mine, the player has lost.
        if (mine[cr, cc]) lost = true;
        // Otherwise opens the square, and maybe its neighbours too.
        else Reveal(mine, open, cr, cc);
    // End of the block that opens a square.
    }
// End of the main game loop.
}

// Shows the text cursor again.
Console.CursorVisible = true;
// If a mine was hit, prints the losing message (\n starts a new line first).
if (lost) Console.WriteLine("\nBOOM! You hit a mine.");
// Otherwise, if every safe square is open, prints the winning message.
else if (OpenCount(open) == W * H - Mines) Console.WriteLine("\nYou cleared the field!");

// ===== methods =====

// Hides the mines anywhere except the first square you opened.
// PlaceMines takes the mine array, the safe square's row and column, and the random maker; returns nothing.
static void PlaceMines(bool[,] mine, int safeR, int safeC, Random random)
// Start of the PlaceMines method.
{
    // Counts how many mines have been hidden so far.
    int placed = 0;
    // Keeps going until all the mines are hidden.
    while (placed < Mines)
    // Start of the loop that hides mines.
    {
        // Picks a random row and a random column.
        int r = random.Next(H), c = random.Next(W);
        // If that square already has a mine or is the safe square, skips to the next try.
        if (mine[r, c] || (r == safeR && c == safeC)) continue;
        // Hides a mine in that square.
        mine[r, c] = true;
        // Adds one to the count of hidden mines.
        placed++;
    // End of the loop that hides mines.
    }
// End of the PlaceMines method.
}

// Counts the mines in the 8 squares around (r, c).
// Around takes the mine array and a square's row and column; gives back a count from 0 to 8.
static int Around(bool[,] mine, int r, int c)
// Start of the Around method.
{
    // Starts the mine count at 0.
    int n = 0;
    // Row offset: -1 is the row above, 0 the same row, 1 the row below.
    for (int dr = -1; dr <= 1; dr++)
        // Column offset: -1 is the column to the left, 0 the same column, 1 the column to the right.
        for (int dc = -1; dc <= 1; dc++)
        // Start of the block for one nearby square.
        {
            // Works out the row (rr) and column (cc) of the nearby square.
            int rr = r + dr, cc = c + dc;
            // If that square is inside the field and holds a mine, adds one to the count.
            if (rr >= 0 && rr < H && cc >= 0 && cc < W && mine[rr, cc]) n++;
        // End of the block for one nearby square.
        }
    // Gives back the number of mines found.
    return n;
// End of the Around method.
}

// Opens a square. If no mine touches it, opens all its neighbours too (the method calls itself).
// Reveal takes the mine and open arrays and a square's row and column; returns nothing.
static void Reveal(bool[,] mine, bool[,] open, int r, int c)
// Start of the Reveal method.
{
    // Stops if the square is outside the field or already open.
    if (r < 0 || r >= H || c < 0 || c >= W || open[r, c]) return;
    // Marks the square as open.
    open[r, c] = true;
    // If any mine touches this square, stops here so it shows its number.
    if (Around(mine, r, c) > 0) return;
    // Row offset from -1 to 1, to visit the rows around this square.
    for (int dr = -1; dr <= 1; dr++)
        // Column offset from -1 to 1, to visit the columns around this square.
        for (int dc = -1; dc <= 1; dc++)
            // Opens each nearby square by calling Reveal again; this spreads until numbered squares are reached.
            Reveal(mine, open, r + dr, c + dc);
// End of the Reveal method.
}

// Counts the open squares; the game is won when all the safe squares are open.
// OpenCount takes the open array and gives back the count as a whole number.
static int OpenCount(bool[,] open)
// Start of the OpenCount method.
{
    // Starts the count at 0.
    int n = 0;
    // Loops over every row.
    for (int r = 0; r < H; r++)
        // Loops over every column in that row.
        for (int c = 0; c < W; c++)
            // If this square is open, adds one to the count.
            if (open[r, c]) n++;
    // Gives back how many squares are open.
    return n;
// End of the OpenCount method.
}

// Prints the whole field on the screen, with the cursor's square shown in [ ] brackets.
// Draw takes the three arrays, the cursor's row and column, and whether the player lost; returns nothing.
static void Draw(bool[,] mine, bool[,] open, bool[,] flag, int cr, int cc, bool lost)
// Start of the Draw method.
{
    // Moves the cursor to the top-left corner so the new field covers the old one.
    Console.SetCursorPosition(0, 0);
    // Prints the title and controls, then an empty line (\n).
    Console.WriteLine("MINEFIELD   arrows move, Space opens, F flags, Esc quits\n");
    // Loops over every row of the field.
    for (int r = 0; r < H; r++)
    // Start of the row loop.
    {
        // Loops over every column in this row.
        for (int c = 0; c < W; c++)
        // Start of the column loop.
        {
            // Will hold the text to show for this square.
            string cell;
            // After a loss, a mine shows as a red star.
            if (lost && mine[r, c]) cell = "\e[91m*\e[0m";
            // Otherwise, if the square is open, it shows a number or a blank.
            else if (open[r, c])
            // Start of the block for an open square.
            {
                // Counts the mines touching this square.
                int n = Around(mine, r, c);
                // Shows a blank if no mine touches it, otherwise the count in cyan.
                cell = n == 0 ? " " : $"\e[96m{n}\e[0m";
            // End of the block for an open square.
            }
            // Otherwise, a flagged square shows a yellow F.
            else if (flag[r, c]) cell = "\e[93mF\e[0m";
            // Otherwise, a closed square shows a gray #.
            else cell = "\e[90m#\e[0m";
            // Prints the square in [ ] if the cursor is on it, otherwise with a space on each side.
            Console.Write(r == cr && c == cc ? $"[{cell}]" : $" {cell} ");
        // End of the column loop.
        }
        // Ends the line after the last square of the row.
        Console.WriteLine();
    // End of the row loop.
    }
// End of the Draw method.
}
