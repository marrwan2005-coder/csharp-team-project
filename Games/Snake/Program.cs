// Snake - arrow keys / WASD to steer, Esc to quit. Uses loops, arrays and methods only.
using System.Text;

const int W = 30, H = 18;                  // playing field in cells (each cell is 2 characters wide)
var random = new Random();

int[] sx = new int[W * H];                 // x of every body part, index 0 = head
int[] sy = new int[W * H];                 // y of every body part
int len = 3;
for (int i = 0; i < len; i++) { sx[i] = W / 2 - i; sy[i] = H / 2; }

int dx = 1, dy = 0;
int score = 0;
(int fx, int fy) = PlaceFood(sx, sy, len, random);

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;
Console.Clear();

bool alive = true;
while (alive)
{
    Draw(sx, sy, len, fx, fy, score);

    // Wait one "tick" (faster as the score grows) while listening for key presses.
    int odx = dx, ody = dy;                // direction we actually moved last, so we can't reverse into ourselves
    var end = DateTime.Now.AddMilliseconds(Math.Max(50, 140 - score * 4));
    while (DateTime.Now < end)
    {
        if (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Escape) { alive = false; break; }
            Steer(key, odx, ody, ref dx, ref dy);
        }
        Thread.Sleep(5);
    }
    if (!alive) break;

    int nx = sx[0] + dx, ny = sy[0] + dy;
    if (nx < 0 || nx >= W || ny < 0 || ny >= H) { alive = false; break; }      // hit a wall
    for (int i = 0; i < len; i++)
        if (sx[i] == nx && sy[i] == ny) alive = false;                          // hit yourself
    if (!alive) break;

    bool ate = nx == fx && ny == fy;
    if (ate) len++;                         // the tail stays put, so the snake grows
    for (int i = len - 1; i > 0; i--) { sx[i] = sx[i - 1]; sy[i] = sy[i - 1]; }
    sx[0] = nx; sy[0] = ny;

    if (ate)
    {
        score++;
        if (len == W * H) break;            // board full: you win
        (fx, fy) = PlaceFood(sx, sy, len, random);
    }
}

Console.SetCursorPosition(0, H + 3);
Console.CursorVisible = true;
Console.WriteLine(len == W * H ? "YOU WIN!" : $"Game over! Final score: {score}");
Console.WriteLine("Press any key to exit...");
if (!Console.IsInputRedirected) Console.ReadKey(true);

// Picks a random free cell for the food.
static (int, int) PlaceFood(int[] sx, int[] sy, int len, Random random)
{
    while (true)
    {
        int x = random.Next(W), y = random.Next(H);
        bool onSnake = false;
        for (int i = 0; i < len; i++)
            if (sx[i] == x && sy[i] == y) onSnake = true;
        if (!onSnake) return (x, y);
    }
}

// Turns the pressed key into a new direction, ignoring a 180-degree reversal.
static void Steer(ConsoleKey key, int odx, int ody, ref int dx, ref int dy)
{
    int ndx = dx, ndy = dy;
    if (key == ConsoleKey.UpArrow || key == ConsoleKey.W) { ndx = 0; ndy = -1; }
    else if (key == ConsoleKey.DownArrow || key == ConsoleKey.S) { ndx = 0; ndy = 1; }
    else if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A) { ndx = -1; ndy = 0; }
    else if (key == ConsoleKey.RightArrow || key == ConsoleKey.D) { ndx = 1; ndy = 0; }

    if (ndx != -odx || ndy != -ody) { dx = ndx; dy = ndy; }
}

// Builds the whole frame as one string (colored with ANSI codes) and prints it in one go: no flicker.
static void Draw(int[] sx, int[] sy, int len, int fx, int fy, int score)
{
    const string Wall = "\e[90m██\e[0m", Head = "\e[92m██\e[0m", Body = "\e[32m██\e[0m", Food = "\e[91m██\e[0m";
    string[,] grid = new string[H, W];
    for (int y = 0; y < H; y++)
        for (int x = 0; x < W; x++) grid[y, x] = "  ";

    grid[fy, fx] = Food;
    for (int i = len - 1; i >= 0; i--) grid[sy[i], sx[i]] = i == 0 ? Head : Body;

    var sb = new StringBuilder();
    sb.AppendLine($"\e[96mSNAKE\e[0m   Score: {score}   (arrows/WASD, Esc quits)");
    for (int x = 0; x < W + 2; x++) sb.Append(Wall);
    sb.AppendLine();
    for (int y = 0; y < H; y++)
    {
        sb.Append(Wall);
        for (int x = 0; x < W; x++) sb.Append(grid[y, x]);
        sb.AppendLine(Wall);
    }
    for (int x = 0; x < W + 2; x++) sb.Append(Wall);

    Console.SetCursorPosition(0, 0);
    Console.Write(sb.ToString());
}
