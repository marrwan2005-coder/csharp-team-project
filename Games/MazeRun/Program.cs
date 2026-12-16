// Maze Run - escape a new random maze every game. Arrow keys move, Esc quits.
// Bring in System.Text so we can use StringBuilder and Encoding.
using System.Text;

// Fixed maze size: 31 columns wide and 15 rows tall.
const int W = 31, H = 15;                     // odd sizes: paths on odd squares, walls in between
// Make a random number maker so every maze is different.
var random = new Random();
// A 2D true/false array: true means that square is a wall.
bool[,] wall = new bool[H, W];
// Loop over every row of the maze.
for (int y = 0; y < H; y++)
    // Loop over every column in this row and make that square a wall.
    for (int x = 0; x < W; x++) wall[y, x] = true;
// Dig the paths of the maze, starting from the square at column 1, row 1.
Carve(wall, 1, 1, random);
// Open one square in the right wall, one row above the bottom, as the way out.
wall[H - 2, W - 1] = false;                   // the exit: a gap in the right-hand wall

// The player starts at column 1, row 1, with 0 steps taken.
int px = 1, py = 1, steps = 0;
// Remember the time the game started, to show how long it took.
DateTime start = DateTime.Now;
// Use UTF-8 so the block characters for the walls show up correctly.
Console.OutputEncoding = Encoding.UTF8;
// Hide the blinking cursor so it does not flicker over the maze.
Console.CursorVisible = false;
// Wipe the console clean before the game starts.
Console.Clear();

// Keep playing until the player reaches the last column, where the exit is.
while (px != W - 1)
// Start of the main game loop; each pass handles one key press.
{
    // Draw the maze, the player and the step count.
    Draw(wall, px, py, steps);
    // Wait for a key and read it without showing it on the screen.
    ConsoleKey key = Console.ReadKey(true).Key;
    // Esc leaves the game loop right away.
    if (key == ConsoleKey.Escape) break;
    // Start the new position as a copy of the current one.
    int nx = px, ny = py;
    // Up arrow moves one row up (row numbers get smaller going up).
    if (key == ConsoleKey.UpArrow) ny--;
    // Down arrow moves one row down.
    if (key == ConsoleKey.DownArrow) ny++;
    // Left arrow moves one column left.
    if (key == ConsoleKey.LeftArrow) nx--;
    // Right arrow moves one column right.
    if (key == ConsoleKey.RightArrow) nx++;
    // If the player tried to move and the new square is not a wall, move there and count a step.
    if ((nx != px || ny != py) && !wall[ny, nx]) { px = nx; py = ny; steps++; }
// End of the main game loop.
}

// Draw the maze one last time to show where the player ended.
Draw(wall, px, py, steps);
// Show the cursor again now that the game is over.
Console.CursorVisible = true;
// If the player reached the exit, print the steps and the seconds taken (F0 = no decimals).
if (px == W - 1) Console.WriteLine($"\nYou escaped in {steps} steps and {(DateTime.Now - start).TotalSeconds:F0} seconds!");

// ===== methods =====

// Digs paths from (x, y): try the four squares two steps away in random order, and when one
// is still solid, knock down the wall in between and keep digging from there (the method calls itself).
// Method that takes the wall grid, a column x, a row y and the random maker, and gives back nothing.
static void Carve(bool[,] wall, int x, int y, Random random)
// Start of the Carve method.
{
    // Turn the current square into an open path.
    wall[y, x] = false;
    // Two arrays for the four directions, each two squares away: right, left, down, up.
    int[] dx = { 2, -2, 0, 0 }, dy = { 0, 0, 2, -2 };
    // Loop backwards from the last direction to the second one, to mix up their order.
    for (int i = 3; i > 0; i--)                // shuffle the four directions
    // Start of the shuffle loop.
    {
        // Pick a random position from 0 to i.
        int j = random.Next(i + 1);
        // Swap the column steps at positions i and j.
        (dx[i], dx[j]) = (dx[j], dx[i]);
        // Swap the row steps at the same positions so each pair stays together.
        (dy[i], dy[j]) = (dy[j], dy[i]);
    // End of the shuffle loop.
    }
    // Loop over the four directions in their new random order.
    for (int i = 0; i < 4; i++)
    // Start of the direction loop.
    {
        // Work out the square two steps away in this direction.
        int nx = x + dx[i], ny = y + dy[i];
        // Check the square is inside the outer walls and is still solid (not dug yet).
        if (nx > 0 && nx < W - 1 && ny > 0 && ny < H - 1 && wall[ny, nx])
        // Start of the block that digs toward that square.
        {
            // Open the wall square halfway between here and there.
            wall[y + dy[i] / 2, x + dx[i] / 2] = false;
            // Keep digging from the new square by calling this same method again.
            Carve(wall, nx, ny, random);
        // End of the digging block.
        }
    // End of the direction loop.
    }
// End of the Carve method.
}

// Builds the whole picture as one piece of text and prints it in one go (no flicker).
// Method that takes the wall grid, the player's column and row and the step count, and gives back nothing.
static void Draw(bool[,] wall, int px, int py, int steps)
// Start of the Draw method.
{
    // Make a StringBuilder to build the whole screen as one piece of text.
    var sb = new StringBuilder();
    // Add the title line with the step count.
    sb.AppendLine($"MAZE RUN   steps: {steps}   reach the gap on the right (arrows, Esc quits)");
    // Loop over every row of the maze, top to bottom.
    for (int y = 0; y < H; y++)
    // Start of the row loop.
    {
        // Loop over every column in this row, left to right.
        for (int x = 0; x < W; x++)
            // Add the yellow player "@@", a blue wall block, or two spaces for an open path.
            sb.Append(x == px && y == py ? "\e[93m@@\e[0m" : wall[y, x] ? "\e[34m██\e[0m" : "  ");
        // Move to a new line at the end of the row.
        sb.AppendLine();
    // End of the row loop.
    }
    // Move the cursor to the top-left corner so the new picture draws over the old one.
    Console.SetCursorPosition(0, 0);
    // Print the whole picture in one go.
    Console.Write(sb.ToString());
// End of the Draw method.
}
