// Maze Run - escape a new random maze every game. Arrow keys move, Esc quits.
using System.Text;

const int W = 31, H = 15;                     // odd sizes: paths on odd squares, walls in between
var random = new Random();
bool[,] wall = new bool[H, W];
for (int y = 0; y < H; y++)
    for (int x = 0; x < W; x++) wall[y, x] = true;
Carve(wall, 1, 1, random);
wall[H - 2, W - 1] = false;                   // the exit: a gap in the right-hand wall

int px = 1, py = 1, steps = 0;
DateTime start = DateTime.Now;
Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;
Console.Clear();

while (px != W - 1)
{
    Draw(wall, px, py, steps);
    ConsoleKey key = Console.ReadKey(true).Key;
    if (key == ConsoleKey.Escape) break;
    int nx = px, ny = py;
    if (key == ConsoleKey.UpArrow) ny--;
    if (key == ConsoleKey.DownArrow) ny++;
    if (key == ConsoleKey.LeftArrow) nx--;
    if (key == ConsoleKey.RightArrow) nx++;
    if ((nx != px || ny != py) && !wall[ny, nx]) { px = nx; py = ny; steps++; }
}

Draw(wall, px, py, steps);
Console.CursorVisible = true;
if (px == W - 1) Console.WriteLine($"\nYou escaped in {steps} steps and {(DateTime.Now - start).TotalSeconds:F0} seconds!");

// ===== methods =====

// Digs paths from (x, y): try the four squares two steps away in random order, and when one
// is still solid, knock down the wall in between and keep digging from there (the method calls itself).
static void Carve(bool[,] wall, int x, int y, Random random)
{
    wall[y, x] = false;
    int[] dx = { 2, -2, 0, 0 }, dy = { 0, 0, 2, -2 };
    for (int i = 3; i > 0; i--)                // shuffle the four directions
    {
        int j = random.Next(i + 1);
        (dx[i], dx[j]) = (dx[j], dx[i]);
        (dy[i], dy[j]) = (dy[j], dy[i]);
    }
    for (int i = 0; i < 4; i++)
    {
        int nx = x + dx[i], ny = y + dy[i];
        if (nx > 0 && nx < W - 1 && ny > 0 && ny < H - 1 && wall[ny, nx])
        {
            wall[y + dy[i] / 2, x + dx[i] / 2] = false;
            Carve(wall, nx, ny, random);
        }
    }
}

// Builds the whole picture as one piece of text and prints it in one go (no flicker).
static void Draw(bool[,] wall, int px, int py, int steps)
{
    var sb = new StringBuilder();
    sb.AppendLine($"MAZE RUN   steps: {steps}   reach the gap on the right (arrows, Esc quits)");
    for (int y = 0; y < H; y++)
    {
        for (int x = 0; x < W; x++)
            sb.Append(x == px && y == py ? "\e[93m@@\e[0m" : wall[y, x] ? "\e[34m██\e[0m" : "  ");
        sb.AppendLine();
    }
    Console.SetCursorPosition(0, 0);
    Console.Write(sb.ToString());
}
