// Brick Breaker - bounce the ball off your paddle and break every brick. Left/right move, Esc quits.
using System.Text;

const int W = 30, H = 20, Paddle = 6, BrickRows = 4;
bool[,] brick = new bool[BrickRows, W];       // bricks fill screen rows 1 to 4
for (int r = 0; r < BrickRows; r++)
    for (int c = 0; c < W; c++) brick[r, c] = true;
int bricksLeft = BrickRows * W;
int pad = (W - Paddle) / 2;                   // left end of the paddle (it lives on the bottom row)
int bx = W / 2, by = H - 3, vx = 1, vy = -1;  // ball position and direction (vy -1 = moving up)
int lives = 3, score = 0;

Console.CursorVisible = false;
Console.Clear();
while (lives > 0 && bricksLeft > 0)
{
    while (Console.KeyAvailable)
    {
        ConsoleKey key = Console.ReadKey(true).Key;
        if (key == ConsoleKey.Escape) lives = 0;
        if (key == ConsoleKey.LeftArrow) pad = Math.Max(0, pad - 2);
        if (key == ConsoleKey.RightArrow) pad = Math.Min(W - Paddle, pad + 2);
    }

    // Bounce off the side walls and the ceiling before moving.
    if (bx + vx < 0 || bx + vx >= W) vx = -vx;
    if (by + vy < 0) vy = -vy;
    int nx = bx + vx, ny = by + vy;

    if (ny >= 1 && ny <= BrickRows && brick[ny - 1, nx])          // hit a brick
    {
        brick[ny - 1, nx] = false;
        bricksLeft--;
        score += 10;
        vy = -vy;
        ny = by;                                                  // bounce back instead of entering
    }
    if (ny == H - 1 && nx >= pad && nx < pad + Paddle)            // hit the paddle
    {
        vy = -1;
        ny = by;
        vx = nx < pad + Paddle / 2 ? -1 : 1;                      // left half sends it left
    }
    bx = nx;
    by = ny;

    if (by >= H)                                                  // missed: lose a life
    {
        lives--;
        bx = pad + Paddle / 2;
        by = H - 3;
        vx = 1;
        vy = -1;
    }

    Draw(brick, pad, bx, by, lives, score);
    Thread.Sleep(60);
}

Console.SetCursorPosition(0, H + 3);
Console.CursorVisible = true;
Console.WriteLine(bricksLeft == 0 ? $"You cleared every brick! Score: {score}" : $"Game over. Score: {score}");

// ===== methods =====

static void Draw(bool[,] brick, int pad, int bx, int by, int lives, int score)
{
    string[] colors = { "\e[91m", "\e[93m", "\e[92m", "\e[96m" };   // one color per brick row
    var sb = new StringBuilder();
    sb.AppendLine($"BRICK BREAKER   score: {score}   lives: {lives}   (left/right, Esc quits)");
    sb.AppendLine("+" + new string('-', W) + "+");
    for (int y = 0; y < H; y++)
    {
        sb.Append('|');
        for (int x = 0; x < W; x++)
        {
            if (x == bx && y == by) sb.Append("\e[97mo\e[0m");
            else if (y >= 1 && y <= BrickRows && brick[y - 1, x]) sb.Append(colors[y - 1] + "#\e[0m");
            else if (y == H - 1 && x >= pad && x < pad + Paddle) sb.Append("\e[96m=\e[0m");
            else sb.Append(' ');
        }
        sb.AppendLine("|");
    }
    Console.SetCursorPosition(0, 0);
    Console.Write(sb.ToString());
}
