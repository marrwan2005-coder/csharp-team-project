// Minefield - open every safe square without hitting a mine. Arrows move, Space opens, F flags, Esc quits.

const int W = 9, H = 9, Mines = 10;
var random = new Random();
bool[,] mine = new bool[H, W];
bool[,] open = new bool[H, W];
bool[,] flag = new bool[H, W];
bool started = false;                  // mines are placed on your first move, so it is always safe
int cr = H / 2, cc = W / 2;            // cursor row and column
bool lost = false;

Console.CursorVisible = false;
Console.Clear();
while (true)
{
    Draw(mine, open, flag, cr, cc, lost);
    if (lost || OpenCount(open) == W * H - Mines) break;

    ConsoleKey key = Console.ReadKey(true).Key;
    if (key == ConsoleKey.Escape) break;
    if (key == ConsoleKey.UpArrow && cr > 0) cr--;
    if (key == ConsoleKey.DownArrow && cr < H - 1) cr++;
    if (key == ConsoleKey.LeftArrow && cc > 0) cc--;
    if (key == ConsoleKey.RightArrow && cc < W - 1) cc++;
    if (key == ConsoleKey.F && !open[cr, cc]) flag[cr, cc] = !flag[cr, cc];
    if ((key == ConsoleKey.Spacebar || key == ConsoleKey.Enter) && !flag[cr, cc])
    {
        if (!started) { PlaceMines(mine, cr, cc, random); started = true; }
        if (mine[cr, cc]) lost = true;
        else Reveal(mine, open, cr, cc);
    }
}

Console.CursorVisible = true;
if (lost) Console.WriteLine("\nBOOM! You hit a mine.");
else if (OpenCount(open) == W * H - Mines) Console.WriteLine("\nYou cleared the field!");

// ===== methods =====

// Hides the mines anywhere except the first square you opened.
static void PlaceMines(bool[,] mine, int safeR, int safeC, Random random)
{
    int placed = 0;
    while (placed < Mines)
    {
        int r = random.Next(H), c = random.Next(W);
        if (mine[r, c] || (r == safeR && c == safeC)) continue;
        mine[r, c] = true;
        placed++;
    }
}

// Counts the mines in the 8 squares around (r, c).
static int Around(bool[,] mine, int r, int c)
{
    int n = 0;
    for (int dr = -1; dr <= 1; dr++)
        for (int dc = -1; dc <= 1; dc++)
        {
            int rr = r + dr, cc = c + dc;
            if (rr >= 0 && rr < H && cc >= 0 && cc < W && mine[rr, cc]) n++;
        }
    return n;
}

// Opens a square. If no mine touches it, opens all its neighbours too (the method calls itself).
static void Reveal(bool[,] mine, bool[,] open, int r, int c)
{
    if (r < 0 || r >= H || c < 0 || c >= W || open[r, c]) return;
    open[r, c] = true;
    if (Around(mine, r, c) > 0) return;
    for (int dr = -1; dr <= 1; dr++)
        for (int dc = -1; dc <= 1; dc++)
            Reveal(mine, open, r + dr, c + dc);
}

static int OpenCount(bool[,] open)
{
    int n = 0;
    for (int r = 0; r < H; r++)
        for (int c = 0; c < W; c++)
            if (open[r, c]) n++;
    return n;
}

static void Draw(bool[,] mine, bool[,] open, bool[,] flag, int cr, int cc, bool lost)
{
    Console.SetCursorPosition(0, 0);
    Console.WriteLine("MINEFIELD   arrows move, Space opens, F flags, Esc quits\n");
    for (int r = 0; r < H; r++)
    {
        for (int c = 0; c < W; c++)
        {
            string cell;
            if (lost && mine[r, c]) cell = "\e[91m*\e[0m";
            else if (open[r, c])
            {
                int n = Around(mine, r, c);
                cell = n == 0 ? " " : $"\e[96m{n}\e[0m";
            }
            else if (flag[r, c]) cell = "\e[93mF\e[0m";
            else cell = "\e[90m#\e[0m";
            Console.Write(r == cr && c == cc ? $"[{cell}]" : $" {cell} ");
        }
        Console.WriteLine();
    }
}
