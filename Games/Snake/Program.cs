// Snake - arrow keys / WASD to steer, Esc to quit. Uses loops, arrays and methods only.
// Lets us use StringBuilder, a tool for building long text quickly.
using System.Text;

// Makes two fixed numbers for the field size: W cells wide and H cells tall.
const int W = 30, H = 18;                  // playing field in cells (each cell is 2 characters wide)
// Creates a random number maker, used to place the food.
var random = new Random();

// An array big enough for a snake that fills the whole field; it holds each part's column.
int[] sx = new int[W * H];                 // x of every body part, index 0 = head
// A matching array that holds each part's row.
int[] sy = new int[W * H];                 // y of every body part
// The snake starts 3 parts long.
int len = 3;
// Lines up the 3 starting parts side by side in the middle, with the head on the right.
for (int i = 0; i < len; i++) { sx[i] = W / 2 - i; sy[i] = H / 2; }

// The snake starts moving right: dx is the column step, dy is the row step.
int dx = 1, dy = 0;
// Starts the score at 0.
int score = 0;
// Calls PlaceFood to pick a free cell for the first food: fx is its column, fy its row.
(int fx, int fy) = PlaceFood(sx, sy, len, random);

// Lets the console show special characters like the block "██".
Console.OutputEncoding = Encoding.UTF8;
// Hides the blinking text cursor so the screen looks clean.
Console.CursorVisible = false;
// Wipes the console window blank before the game starts.
Console.Clear();

// true while the snake is alive; false ends the game loop.
bool alive = true;
// The main game loop: each pass is one step of the snake.
while (alive)
// Start of the main game loop.
{
    // Draws the field, the snake, the food and the score.
    Draw(sx, sy, len, fx, fy, score);

    // Wait one "tick" (faster as the score grows) while listening for key presses.
    // Saves the current direction before any key changes it.
    int odx = dx, ody = dy;                // direction we actually moved last, so we can't reverse into ourselves
    // Works out when this tick ends: 140 ms minus 4 per point, but never under 50 ms.
    var end = DateTime.Now.AddMilliseconds(Math.Max(50, 140 - score * 4));
    // Keeps looping until the tick's end time is reached.
    while (DateTime.Now < end)
    // Start of the waiting loop.
    {
        // Checks if a key has been pressed, so the game does not stop and wait for one.
        if (Console.KeyAvailable)
        // Start of the block that handles the pressed key.
        {
            // Reads the pressed key without showing it on the screen.
            var key = Console.ReadKey(true).Key;
            // If the key is Escape, marks the snake as not alive and leaves the waiting loop.
            if (key == ConsoleKey.Escape) { alive = false; break; }
            // Calls Steer to update dx and dy from the key (ref lets Steer change them).
            Steer(key, odx, ody, ref dx, ref dy);
        // End of the key-handling block.
        }
        // Pauses for 5 milliseconds so the waiting loop does not use all the computer's power.
        Thread.Sleep(5);
    // End of the waiting loop.
    }
    // If Escape was pressed, leaves the main game loop too.
    if (!alive) break;

    // Works out the head's next cell: column nx and row ny.
    int nx = sx[0] + dx, ny = sy[0] + dy;
    // If the next cell is outside the field, the snake hit a wall and the game ends.
    if (nx < 0 || nx >= W || ny < 0 || ny >= H) { alive = false; break; }      // hit a wall
    // Loops over every part of the snake.
    for (int i = 0; i < len; i++)
        // If a part is already on the next cell, the snake would bite itself.
        if (sx[i] == nx && sy[i] == ny) alive = false;                          // hit yourself
    // If the snake bit itself, leaves the main game loop.
    if (!alive) break;

    // true if the next cell is where the food is.
    bool ate = nx == fx && ny == fy;
    // If the food is eaten, the snake gets one part longer.
    if (ate) len++;                         // the tail stays put, so the snake grows
    // Moves each part into the place of the part in front of it, from the tail up to behind the head.
    for (int i = len - 1; i > 0; i--) { sx[i] = sx[i - 1]; sy[i] = sy[i - 1]; }
    // Moves the head into the new cell.
    sx[0] = nx; sy[0] = ny;

    // Checks if the food was eaten this step.
    if (ate)
    // Start of the block for eating food.
    {
        // Adds one point to the score.
        score++;
        // If the snake fills every cell, there is no room for food, so the game is won.
        if (len == W * H) break;            // board full: you win
        // Places a new food on a free cell.
        (fx, fy) = PlaceFood(sx, sy, len, random);
    // End of the block for eating food.
    }
// End of the main game loop.
}

// Moves the cursor below the field so the message appears under it.
Console.SetCursorPosition(0, H + 3);
// Shows the text cursor again.
Console.CursorVisible = true;
// Prints "YOU WIN!" if the field is full, otherwise prints the final score.
Console.WriteLine(len == W * H ? "YOU WIN!" : $"Game over! Final score: {score}");
// Tells the player how to close the game.
Console.WriteLine("Press any key to exit...");
// Waits for a key press, but only when a real keyboard is attached.
if (!Console.IsInputRedirected) Console.ReadKey(true);

// Picks a random free cell for the food.
// PlaceFood takes the snake arrays, its length and the random maker; gives back a free (column, row).
static (int, int) PlaceFood(int[] sx, int[] sy, int len, Random random)
// Start of the PlaceFood method.
{
    // Loops forever until a free cell is found (the return below ends it).
    while (true)
    // Start of the loop that tries random cells.
    {
        // Picks a random column from 0 to W - 1 and a random row from 0 to H - 1.
        int x = random.Next(W), y = random.Next(H);
        // Starts by assuming the cell is free.
        bool onSnake = false;
        // Loops over every part of the snake.
        for (int i = 0; i < len; i++)
            // If a part is on this cell, the cell is not free.
            if (sx[i] == x && sy[i] == y) onSnake = true;
        // If no part is on the cell, gives it back as the food's place.
        if (!onSnake) return (x, y);
    // End of the loop that tries random cells.
    }
// End of the PlaceFood method.
}

// Turns the pressed key into a new direction, ignoring a 180-degree reversal.
// Steer takes the key, the last direction, and dx/dy by ref so it can change them; gives back nothing.
static void Steer(ConsoleKey key, int odx, int ody, ref int dx, ref int dy)
// Start of the Steer method.
{
    // Starts the new direction as the current one, in case the key is not an arrow or WASD.
    int ndx = dx, ndy = dy;
    // Up arrow or W: move up, so the row step is -1 (row numbers grow going down).
    if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) { ndx = 0; ndy = -1; }
    // Down arrow or S: move down, so the row step is +1.
    else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) { ndx = 0; ndy = 1; }
    // Left arrow or A: move left, so the column step is -1.
    else if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A) { ndx = -1; ndy = 0; }
    // Right arrow or D: move right, so the column step is +1.
    else if (key == ConsoleKey.RightArrow || key == ConsoleKey.D) { ndx = 1; ndy = 0; }

    // Uses the new direction only if it is not the exact opposite of the last move.
    if (ndx != -odx || ndy != -ody) { dx = ndx; dy = ndy; }
// End of the Steer method.
}

// Builds the whole frame as one string (colored with ANSI codes) and prints it in one go: no flicker.
// Draw takes the snake arrays, its length, the food's place and the score; gives back nothing.
static void Draw(int[] sx, int[] sy, int len, int fx, int fy, int score)
// Start of the Draw method.
{
    // Four fixed texts: colored blocks for the wall, the head, the body and the food.
    const string Wall = "\e[90m██\e[0m", Head = "\e[92m██\e[0m", Body = "\e[32m██\e[0m", Food = "\e[91m██\e[0m";
    // A 2D array of text, one entry per cell of the field.
    string[,] grid = new string[H, W];
    // Loops over every row of the field.
    for (int y = 0; y < H; y++)
        // Loops over every column and fills each cell with two spaces (empty).
        for (int x = 0; x < W; x++) grid[y, x] = "  ";

    // Puts the food block in the food's cell.
    grid[fy, fx] = Food;
    // Puts each part in its cell, from the tail to the head; index 0 gets the head color.
    for (int i = len - 1; i >= 0; i--) grid[sy[i], sx[i]] = i == 0 ? Head : Body;

    // Creates a StringBuilder to collect the whole frame as one piece of text.
    var sb = new StringBuilder();
    // Adds the title line with the score and the controls.
    sb.AppendLine($"\e[96mSNAKE\e[0m   Score: {score}   (arrows/WASD, Esc quits)");
    // Adds W + 2 wall blocks for the top wall (the +2 is for the two corners).
    for (int x = 0; x < W + 2; x++) sb.Append(Wall);
    // Ends the top wall line.
    sb.AppendLine();
    // Loops over every row of the field.
    for (int y = 0; y < H; y++)
    // Start of the row loop.
    {
        // Adds the left wall block for this row.
        sb.Append(Wall);
        // Adds every cell of this row.
        for (int x = 0; x < W; x++) sb.Append(grid[y, x]);
        // Adds the right wall block and ends the line.
        sb.AppendLine(Wall);
    // End of the row loop.
    }
    // Adds W + 2 wall blocks for the bottom wall.
    for (int x = 0; x < W + 2; x++) sb.Append(Wall);

    // Moves the cursor to the top-left corner so the new frame covers the old one.
    Console.SetCursorPosition(0, 0);
    // Prints the whole frame at once.
    Console.Write(sb.ToString());
// End of the Draw method.
}
