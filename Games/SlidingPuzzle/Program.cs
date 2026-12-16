// Sliding Puzzle - put the tiles 1-15 back in order. Arrow keys slide a tile into the gap, Esc quits.

// The board is 4 by 4 squares.
const int N = 4;
// Make a 4 by 4 grid of whole numbers to hold the tiles.
int[,] grid = new int[N, N];                    // 0 = the empty gap
// Fill the grid in order; i / N is the row, i % N is the column, and the last square gets 0.
for (int i = 0; i < N * N; i++) grid[i / N, i % N] = (i + 1) % (N * N);   // 1..15, then 0
// The gap starts in the bottom-right corner (N - 1 because positions start at 0).
int gr = N - 1, gc = N - 1;                     // where the gap is
// Make a random number maker for shuffling.
var random = new Random();

// Shuffle by making 300 random legal moves, so the puzzle can always be solved.
// Two arrays of directions: up, down, left, right (row change and column change).
int[] dr = { -1, 1, 0, 0 }, dc = { 0, 0, -1, 1 };
// Repeat 300 times to mix up the tiles.
for (int i = 0; i < 300; i++)
// Start of the shuffle loop.
{
    // Pick a random direction number from 0 to 3.
    int d = random.Next(4);
    // Try to move the gap that way (it does nothing at the edge).
    Slide(grid, ref gr, ref gc, dr[d], dc[d]);
// End of the shuffle loop.
}
// The move counter starts at 0 after shuffling.
int moves = 0;

// Hide the blinking cursor so the board looks clean.
Console.CursorVisible = false;
// Wipe the console clean before the game starts.
Console.Clear();
// Keep playing until the tiles are back in order.
while (!Solved(grid))
// Start of the main game loop; each pass handles one key press.
{
    // Draw the board and the move count.
    Draw(grid, moves);
    // Wait for a key and read it without showing it on the screen.
    ConsoleKey key = Console.ReadKey(true).Key;
    // Esc leaves the game loop right away.
    if (key == ConsoleKey.Escape) break;
    // The arrow says which way a TILE moves, so the gap moves the opposite way.
    // Start by saying nothing has moved yet.
    bool moved = false;
    // Up arrow: the tile below slides up, so the gap moves down one row.
    if (key == ConsoleKey.UpArrow) moved = Slide(grid, ref gr, ref gc, 1, 0);
    // Down arrow: the tile above slides down, so the gap moves up one row.
    if (key == ConsoleKey.DownArrow) moved = Slide(grid, ref gr, ref gc, -1, 0);
    // Left arrow: the tile on the right slides left, so the gap moves right.
    if (key == ConsoleKey.LeftArrow) moved = Slide(grid, ref gr, ref gc, 0, 1);
    // Right arrow: the tile on the left slides right, so the gap moves left.
    if (key == ConsoleKey.RightArrow) moved = Slide(grid, ref gr, ref gc, 0, -1);
    // Count the move only if a tile really moved.
    if (moved) moves++;
// End of the main game loop.
}

// Draw the board one last time to show the final state.
Draw(grid, moves);
// Show the cursor again now that the game is over.
Console.CursorVisible = true;
// Print a win message with the move count if solved, otherwise say goodbye.
Console.WriteLine(Solved(grid) ? $"\nSolved in {moves} moves!" : "\nBye!");

// ===== methods =====

// Moves the gap by (dr, dc) by swapping it with the tile there. Returns false at the edge.
// Method that takes the grid, the gap's row and column (ref lets it change them) and a direction.
static bool Slide(int[,] g, ref int gr, ref int gc, int dr, int dc)
// Start of the Slide method.
{
    // Work out the row and column of the tile next to the gap in that direction.
    int r = gr + dr, c = gc + dc;
    // If that spot is outside the board, do nothing and give back false.
    if (r < 0 || r >= N || c < 0 || c >= N) return false;
    // Move the tile into the gap's square.
    g[gr, gc] = g[r, c];
    // The tile's old square becomes the new gap (0).
    g[r, c] = 0;
    // Remember the gap's new row.
    gr = r;
    // Remember the gap's new column.
    gc = c;
    // Give back true because a tile moved.
    return true;
// End of the Slide method.
}

// Solved when the squares hold 1, 2, 3 ... 15 in reading order.
// Method that takes the grid and gives back true if it is solved, false if not.
static bool Solved(int[,] g)
// Start of the Solved method.
{
    // Loop over the first 15 squares (N * N - 1, because the last one is the gap).
    for (int i = 0; i < N * N - 1; i++)
        // If a square does not hold the number i + 1, the puzzle is not solved yet.
        if (g[i / N, i % N] != i + 1) return false;
    // Every square was right, so give back true.
    return true;
// End of the Solved method.
}

// Draws the title, the move count and the 4 by 4 board of tiles.
// Method that takes the grid and the move count, and gives back nothing (void).
static void Draw(int[,] g, int moves)
// Start of the Draw method.
{
    // Move the cursor to the top-left corner so the new board draws over the old one.
    Console.SetCursorPosition(0, 0);
    // Print the title with the number of moves, then an empty line.
    Console.WriteLine($"SLIDING PUZZLE   moves: {moves}   (arrows slide, Esc quits)\n");
    // Loop over every row, top to bottom.
    for (int r = 0; r < N; r++)
    // Start of the row loop.
    {
        // Loop over every column in this row, left to right.
        for (int c = 0; c < N; c++)
        // Start of the column loop.
        {
            // Get the tile number on this square.
            int v = g[r, c];
            // Use green if the tile is already in its right place, otherwise white.
            string color = v == r * N + c + 1 ? "\e[92m" : "\e[97m";   // green = already in place
            // Print 4 spaces for the gap, or the tile number 3 wide in its color.
            Console.Write(v == 0 ? "    " : $"{color}{v,3}\e[0m ");
        // End of the column loop.
        }
        // End the row and add an empty line to space the rows out.
        Console.WriteLine("\n");
    // End of the row loop.
    }
// End of the Draw method.
}
