// Brick Breaker - bounce the ball off your paddle and break every brick. Left/right move, Esc quits.
// Bring in System.Text so we can use StringBuilder to build the screen picture.
using System.Text;

// Fixed numbers: board width 30, height 20, paddle 6 wide, and 4 rows of bricks.
const int W = 30, H = 20, Paddle = 6, BrickRows = 4;
// A 2D array of true/false: true means a brick is still standing at that row and column.
bool[,] brick = new bool[BrickRows, W];       // bricks fill screen rows 1 to 4
// Loop over every brick row, r going from 0 to 3.
for (int r = 0; r < BrickRows; r++)
    // Loop over every column in this row and put a brick there (true).
    for (int c = 0; c < W; c++) brick[r, c] = true;
// Count how many bricks there are at the start: rows times columns.
int bricksLeft = BrickRows * W;
// Put the paddle in the middle: take the free space and split it in half.
int pad = (W - Paddle) / 2;                   // left end of the paddle (it lives on the bottom row)
// Start the ball in the middle, near the bottom, moving right (vx 1) and up (vy -1).
int bx = W / 2, by = H - 3, vx = 1, vy = -1;  // ball position and direction (vy -1 = moving up)
// The player starts with 3 lives and a score of 0.
int lives = 3, score = 0;

// Hide the blinking cursor so it does not flicker over the game.
Console.CursorVisible = false;
// Wipe the console clean before the game starts.
Console.Clear();
// Keep playing while the player has lives and there are bricks left.
while (lives > 0 && bricksLeft > 0)
// Start of the main game loop; each pass is one frame.
{
    // Loop while there are key presses waiting, so none are missed.
    while (Console.KeyAvailable)
    // Start of the key-reading loop.
    {
        // Read the next key without showing it on the screen (true = hide it).
        ConsoleKey key = Console.ReadKey(true).Key;
        // Esc sets lives to 0, which ends the game loop.
        if (key == ConsoleKey.Escape) lives = 0;
        // Left arrow moves the paddle 2 squares left, but never past 0.
        if (key == ConsoleKey.LeftArrow) pad = Math.Max(0, pad - 2);
        // Right arrow moves the paddle 2 squares right, but never past the right wall.
        if (key == ConsoleKey.RightArrow) pad = Math.Min(W - Paddle, pad + 2);
    // End of the key-reading loop.
    }

    // Bounce off the side walls and the ceiling before moving.
    // If the next step would leave the left or right side, flip the sideways direction.
    if (bx + vx < 0 || bx + vx >= W) vx = -vx;
    // If the next step would go above the top, flip the up/down direction.
    if (by + vy < 0) vy = -vy;
    // Work out where the ball wants to go next.
    int nx = bx + vx, ny = by + vy;

    // Check if the new spot is on screen rows 1 to 4 and a brick is there (ny - 1 turns screen row 1 into array row 0).
    if (ny >= 1 && ny <= BrickRows && brick[ny - 1, nx])          // hit a brick
    // Start of the block that handles hitting a brick.
    {
        // Remove the brick by setting it to false.
        brick[ny - 1, nx] = false;
        // One fewer brick is left.
        bricksLeft--;
        // Each brick is worth 10 points.
        score += 10;
        // Flip the up/down direction so the ball bounces.
        vy = -vy;
        // Keep the ball on its old row this frame.
        ny = by;                                                  // bounce back instead of entering
    // End of the brick-hit block.
    }
    // Check if the ball reaches the bottom row right where the paddle is.
    if (ny == H - 1 && nx >= pad && nx < pad + Paddle)            // hit the paddle
    // Start of the block that handles hitting the paddle.
    {
        // Send the ball upward again.
        vy = -1;
        // Keep the ball on its old row so it does not sink into the paddle.
        ny = by;
        // Hitting the left half sends the ball left (-1), the right half sends it right (1).
        vx = nx < pad + Paddle / 2 ? -1 : 1;                      // left half sends it left
    // End of the paddle-hit block.
    }
    // Move the ball to its new column.
    bx = nx;
    // Move the ball to its new row.
    by = ny;

    // Check if the ball fell below the board.
    if (by >= H)                                                  // missed: lose a life
    // Start of the block that handles a missed ball.
    {
        // Take away one life.
        lives--;
        // Put the ball back above the middle of the paddle.
        bx = pad + Paddle / 2;
        // Put the ball a few rows above the bottom.
        by = H - 3;
        // Make the ball move right again.
        vx = 1;
        // Make the ball move up again.
        vy = -1;
    // End of the missed-ball block.
    }

    // Draw the bricks, paddle, ball, lives and score on the screen.
    Draw(brick, pad, bx, by, lives, score);
    // Wait 60 milliseconds so the game does not run too fast.
    Thread.Sleep(60);
// End of the main game loop.
}

// Move the cursor to a spot below the board to print the final message.
Console.SetCursorPosition(0, H + 3);
// Show the cursor again now that the game is over.
Console.CursorVisible = true;
// Print a win message if no bricks are left, otherwise a game over message, with the score.
Console.WriteLine(bricksLeft == 0 ? $"You cleared every brick! Score: {score}" : $"Game over. Score: {score}");

// ===== methods =====

// Draws the whole game screen: title line, border, bricks, ball and paddle.
// Method that takes the bricks, paddle spot, ball spot, lives and score, and gives back nothing (void).
static void Draw(bool[,] brick, int pad, int bx, int by, int lives, int score)
// Start of the Draw method.
{
    // An array of color codes, one for each brick row (red, yellow, green, cyan).
    string[] colors = { "\e[91m", "\e[93m", "\e[92m", "\e[96m" };   // one color per brick row
    // Make a StringBuilder to build the whole screen as one piece of text.
    var sb = new StringBuilder();
    // Add the title line with the score and lives.
    sb.AppendLine($"BRICK BREAKER   score: {score}   lives: {lives}   (left/right, Esc quits)");
    // Add the top border: a plus, W dashes, and another plus.
    sb.AppendLine("+" + new string('-', W) + "+");
    // Loop over every row of the board, top to bottom.
    for (int y = 0; y < H; y++)
    // Start of the row loop.
    {
        // Add the left wall of this row.
        sb.Append('|');
        // Loop over every column in this row, left to right.
        for (int x = 0; x < W; x++)
        // Start of the column loop.
        {
            // If the ball is on this square, draw a white "o".
            if (x == bx && y == by) sb.Append("\e[97mo\e[0m");
            // Otherwise, if a brick is here, draw "#" in that row's color.
            else if (y >= 1 && y <= BrickRows && brick[y - 1, x]) sb.Append(colors[y - 1] + "#\e[0m");
            // Otherwise, if the paddle covers this square on the bottom row, draw "=".
            else if (y == H - 1 && x >= pad && x < pad + Paddle) sb.Append("\e[96m=\e[0m");
            // Otherwise the square is empty, so draw a space.
            else sb.Append(' ');
        // End of the column loop.
        }
        // Add the right wall and move to a new line.
        sb.AppendLine("|");
    // End of the row loop.
    }
    // Move the cursor to the top-left corner so the new picture draws over the old one.
    Console.SetCursorPosition(0, 0);
    // Print the whole picture in one go so it does not flicker.
    Console.Write(sb.ToString());
// End of the Draw method.
}
