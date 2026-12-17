// Dot Chase - eat every dot in the maze before the chasers catch you. Arrow keys or WASD, Esc quits.
// Bring in System.Text so we can use StringBuilder to build the screen picture.
using System.Text;

// Fixed numbers: the maze is 13 rows tall and 21 columns wide.
const int H = 13, W = 21;
// The maze drawn as text: # is a wall, . is a dot, o is a power dot, a space is empty floor.
string[] layout =
// Start of the list of maze rows.
{
    // Row 0: the top wall.
    "#####################",
    // Row 1: a corridor with a power dot in each corner.
    "#o........#........o#",
    // Row 2: wall blocks with gaps between them.
    "#.###.###.#.###.###.#",
    // Row 3: a long open corridor.
    "#...................#",
    // Row 4: more wall blocks.
    "#.###.#.#####.#.###.#",
    // Row 5: short corridors.
    "#.....#...#...#.....#",
    // Row 6: two narrow passages lead down to the middle.
    "#####.###.#.###.#####",
    // Row 7: the middle corridor, where the chasers start.
    "#...................#",
    // Row 8: wall blocks again.
    "#.###.#.#####.#.###.#",
    // Row 9: corridors on both sides.
    "#...#.....#.....#...#",
    // Row 10: walls with gaps that lead to the bottom row.
    "###.#.#.#####.#.#.###",
    // Row 11: the bottom corridor with a power dot in each corner.
    "#o....#.......#....o#",
    // Row 12: the bottom wall.
    "#####################"
// End of the list of maze rows.
};

// A 2D array of characters that we can change while playing (dots get eaten).
char[,] grid = new char[H, W];
// Counts the dots (and power dots) still left to eat.
int dotsLeft = 0;
// Loop over every row of the maze.
for (int r = 0; r < H; r++)
    // Loop over every column of this row.
    for (int c = 0; c < W; c++)
    // Start of the column loop.
    {
        // Copy the character from the text layout into the grid.
        grid[r, c] = layout[r][c];
        // If it is a dot or a power dot, count it.
        if (grid[r, c] == '.' || grid[r, c] == 'o') dotsLeft++;
    // End of the column loop.
    }

// The player's row and column: start near the bottom middle.
int pr = 11, pc = 10;
// The direction the player is moving now (dr = rows, dc = columns); 0, 0 means standing still.
int dr = 0, dc = 0;
// The direction the player asked for with the last key press.
int wantR = 0, wantC = 0;
// Three chasers: their rows and columns, all starting in the middle corridor.
int[] cr = { 7, 7, 7 }, cc = { 9, 10, 11 };
// Lives left, the score, ticks of power left, and a counter of ticks played.
int lives = 3, score = 0, boost = 0, tick = 0;
// A random number maker for the chasers' wandering.
var random = new Random();

// Make sure the console can show the wall blocks and dots.
Console.OutputEncoding = Encoding.UTF8;
// Hide the blinking cursor so it does not flicker over the game.
Console.CursorVisible = false;
// Wipe the console clean before the game starts.
Console.Clear();
// Keep playing while there are lives left and dots left to eat.
while (lives > 0 && dotsLeft > 0)
// Start of the main game loop; each pass is one tick of the game.
{
    // Loop while there are key presses waiting, so none are missed.
    while (Console.KeyAvailable)
    // Start of the key-reading loop.
    {
        // Read the next key without showing it on the screen (true = hide it).
        ConsoleKey key = Console.ReadKey(true).Key;
        // Esc ends the game by taking all the lives away.
        if (key == ConsoleKey.Escape) lives = 0;
        // Up arrow or W asks to go up (row - 1).
        if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) { wantR = -1; wantC = 0; }
        // Down arrow or S asks to go down (row + 1).
        if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) { wantR = 1; wantC = 0; }
        // Left arrow or A asks to go left (column - 1).
        if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A) { wantR = 0; wantC = -1; }
        // Right arrow or D asks to go right (column + 1).
        if (key == ConsoleKey.RightArrow || key == ConsoleKey.D) { wantR = 0; wantC = 1; }
    // End of the key-reading loop.
    }

    // Turn to the asked direction as soon as the square that way is not a wall.
    if (grid[pr + wantR, pc + wantC] != '#') { dr = wantR; dc = wantC; }
    // Walk one square in the current direction if it is not a wall.
    if (grid[pr + dr, pc + dc] != '#') { pr += dr; pc += dc; }
    // If the player stands on a dot: clear it, score 10 and count it as eaten.
    if (grid[pr, pc] == '.') { grid[pr, pc] = ' '; score += 10; dotsLeft--; }
    // Otherwise, if it is a power dot: clear it, score 50 and start 40 ticks of power.
    else if (grid[pr, pc] == 'o') { grid[pr, pc] = ' '; score += 50; dotsLeft--; boost = 40; }

    // Check for a collision twice: after the player moved, and again after the chasers moved.
    for (int phase = 0; phase < 2; phase++)
    // Start of the collision loop.
    {
        // On the second pass only, move the chasers (every other tick, so you are faster than them).
        if (phase == 1 && tick % 2 == 0) MoveChasers(grid, cr, cc, pr, pc, boost > 0, random);
        // Find which chaser (if any) is on the player's square; -1 means none.
        int hit = ChaserAt(cr, cc, pr, pc);
        // Powered up: eat the chaser, score 200 and send it back to the middle.
        if (hit >= 0 && boost > 0) { score += 200; cr[hit] = 7; cc[hit] = 10; }
        // Otherwise, if a chaser touched you, you lose a life.
        else if (hit >= 0)
        // Start of the block that handles being caught.
        {
            // Take away one life.
            lives--;
            // Put the player back at the start square.
            pr = 11; pc = 10;
            // Stop the player and forget the last key press.
            dr = 0; dc = 0; wantR = 0; wantC = 0;
            // Loop over every chaser and put it back in the middle corridor.
            for (int i = 0; i < cr.Length; i++) { cr[i] = 7; cc[i] = 9 + i; }
            // Leave the collision loop so the same catch is not counted twice.
            break;
        // End of the caught block.
        }
    // End of the collision loop.
    }

    // Count down the power time while it is running.
    if (boost > 0) boost--;
    // Count this tick (the chasers use it to move every other tick).
    tick++;
    // Draw the maze, the player, the chasers, the lives and the score.
    Draw(grid, pr, pc, cr, cc, boost, lives, score);
    // Wait 140 milliseconds so the game does not run too fast.
    Thread.Sleep(140);
// End of the main game loop.
}

// Move the cursor to a spot below the board to print the final message.
Console.SetCursorPosition(0, H + 3);
// Show the cursor again now that the game is over.
Console.CursorVisible = true;
// Print a win message if every dot is gone, otherwise a game over message, with the score.
Console.WriteLine(dotsLeft == 0 ? $"You ate every dot! Score: {score}" : $"Game over. Score: {score}");

// ===== methods =====

// Finds which chaser is standing on row r, column c; gives back -1 if there is none.
// Method that takes the chaser rows, chaser columns, and a row and column to look at, and gives back a whole number.
static int ChaserAt(int[] cr, int[] cc, int r, int c)
// Start of the ChaserAt method.
{
    // Loop over every chaser.
    for (int i = 0; i < cr.Length; i++)
        // If this chaser is on the square we are asking about, give back its number.
        if (cr[i] == r && cc[i] == c) return i;
    // No chaser is there, so give back -1.
    return -1;
// End of the ChaserAt method.
}

// Moves every chaser one square: towards the player, or away from the player when powered up.
// Method that takes the maze, the chaser spots, the player's spot, a scared flag and the random maker, and gives back nothing.
static void MoveChasers(char[,] grid, int[] cr, int[] cc, int pr, int pc, bool scared, Random random)
// Start of the MoveChasers method.
{
    // The row change for each of the four directions: up, down, left, right.
    int[] dRow = { -1, 1, 0, 0 };
    // The column change for each of the four directions: up, down, left, right.
    int[] dCol = { 0, 0, -1, 1 };
    // Loop over every chaser.
    for (int i = 0; i < cr.Length; i++)
    // Start of the chaser loop.
    {
        // The best direction found so far (-1 means none yet) and its cost (lower is better).
        int best = -1, bestCost = 0;
        // Each chaser wanders at random sometimes: 10% for the first one, 30% for the next, then 50%.
        bool wander = random.Next(100) < 10 + 20 * i;
        // Try each of the four directions.
        for (int d = 0; d < 4; d++)
        // Start of the direction loop.
        {
            // Work out the square we would reach in this direction.
            int nr = cr[i] + dRow[d], nc = cc[i] + dCol[d];
            // Skip this direction if a wall is there.
            if (grid[nr, nc] == '#') continue;
            // The cost is the walking distance (rows plus columns) from that square to the player.
            int cost = Math.Abs(nr - pr) + Math.Abs(nc - pc);
            // When scared, flip the cost so the chaser prefers squares far from the player.
            if (scared) cost = -cost;
            // When wandering, ignore the distance and use a random cost instead.
            if (wander) cost = random.Next(100);
            // Keep this direction if it is the first one or cheaper than the best so far.
            if (best == -1 || cost < bestCost) { best = d; bestCost = cost; }
        // End of the direction loop.
        }
        // Move the chaser one square in the best direction.
        cr[i] += dRow[best]; cc[i] += dCol[best];
    // End of the chaser loop.
    }
// End of the MoveChasers method.
}

// Draws the whole game screen: title line, maze, player, chasers and status.
// Method that takes the maze, the player and chaser spots, the power time, the lives and the score, and gives back nothing.
static void Draw(char[,] grid, int pr, int pc, int[] cr, int[] cc, int boost, int lives, int score)
// Start of the Draw method.
{
    // Color codes for the three chasers: red, pink and cyan.
    string[] colors = { "\e[91m", "\e[95m", "\e[96m" };
    // Make a StringBuilder to build the whole screen as one piece of text.
    var sb = new StringBuilder();
    // Choose the hint text: a power message while powered up, otherwise the controls.
    string hint = boost > 0 ? "POWER! eat the chasers" : "arrows or WASD, Esc quits";
    // Add the title line with the score, the lives and the hint (spaces wipe old text).
    sb.AppendLine($"DOT CHASE   score: {score}   lives: {lives}   {hint}        ");
    // Loop over every row of the maze, top to bottom.
    for (int r = 0; r < grid.GetLength(0); r++)
    // Start of the row loop.
    {
        // Loop over every column in this row, left to right.
        for (int c = 0; c < grid.GetLength(1); c++)
        // Start of the column loop.
        {
            // Find which chaser (if any) is on this square.
            int ghost = ChaserAt(cr, cc, r, c);
            // If the player is here, draw a yellow C.
            if (r == pr && c == pc) sb.Append("\e[93mC \e[0m");
            // Otherwise, if a chaser is here, draw an M: blue when scared, else its own color.
            else if (ghost >= 0) sb.Append((boost > 0 ? "\e[94m" : colors[ghost]) + "M \e[0m");
            // Otherwise, if it is a wall, draw a blue block two characters wide.
            else if (grid[r, c] == '#') sb.Append("\e[34m██\e[0m");
            // Otherwise, if it is a dot, draw a small white dot.
            else if (grid[r, c] == '.') sb.Append("\e[97m· \e[0m");
            // Otherwise, if it is a power dot, draw a bright yellow o.
            else if (grid[r, c] == 'o') sb.Append("\e[93mo \e[0m");
            // Otherwise the square is empty, so draw two spaces.
            else sb.Append("  ");
        // End of the column loop.
        }
        // End this row of the picture and start a new line.
        sb.AppendLine();
    // End of the row loop.
    }
    // Move the cursor to the top-left corner so the new picture draws over the old one.
    Console.SetCursorPosition(0, 0);
    // Print the whole picture in one go so it does not flicker.
    Console.Write(sb.ToString());
// End of the Draw method.
}
