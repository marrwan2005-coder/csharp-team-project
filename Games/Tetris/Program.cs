// Tetris - left/right move, up or X rotate, down soft-drop, Space hard-drop, Esc quit.
using System.Text;

const int W = 10, H = 20;                          // the board: 10 columns, 20 rows
int[] points = { 0, 100, 300, 500, 800 };          // score for clearing 0, 1, 2, 3, 4 lines at once

var random = new Random();
int[,] board = new int[H, W];                      // 0 = empty, 1-7 = a locked block (the number is its color)
int score = 0, lines = 0;

int current = random.Next(7);                      // which of the 7 pieces is falling
int next = random.Next(7);                         // which one comes after it
(int[,] shape, int px) = Spawn(current);           // the falling piece's grid and its column
int py = 0;                                        // its row (0 = top)

Console.OutputEncoding = Encoding.UTF8;
Console.CursorVisible = false;
Console.Clear();

bool running = true;
bool redraw = true;
var lastDrop = DateTime.Now;

while (running)
{
    int level = lines / 10 + 1;
    int dropMs = Math.Max(80, 600 - (level - 1) * 50);   // higher level = faster fall

    if (Console.KeyAvailable)
    {
        var key = Console.ReadKey(true).Key;
        if (key == ConsoleKey.Escape) break;
        else if (key == ConsoleKey.LeftArrow && !Collides(board, shape, px - 1, py)) px--;
        else if (key == ConsoleKey.RightArrow && !Collides(board, shape, px + 1, py)) px++;
        else if (key == ConsoleKey.DownArrow && !Collides(board, shape, px, py + 1)) { py++; lastDrop = DateTime.Now; }
        else if (key == ConsoleKey.UpArrow || key == ConsoleKey.X) shape = TryRotate(board, shape, ref px, py);
        else if (key == ConsoleKey.Spacebar)
        {
            while (!Collides(board, shape, px, py + 1)) py++;   // slide all the way down
            lastDrop = DateTime.MinValue;                       // lock it on the very next step
        }
        redraw = true;
    }

    if ((DateTime.Now - lastDrop).TotalMilliseconds >= dropMs)
    {
        lastDrop = DateTime.Now;
        if (!Collides(board, shape, px, py + 1))
        {
            py++;                                               // fall one row
        }
        else
        {
            Lock(board, shape, px, py, current + 1);            // it landed: stamp it into the board
            int cleared = ClearLines(board);
            lines += cleared;
            score += points[cleared] * level;
            current = next;
            next = random.Next(7);
            (shape, px) = Spawn(current);
            py = 0;
            if (Collides(board, shape, px, py)) running = false;  // no room for the new piece: game over
        }
        redraw = true;
    }

    if (redraw) { Draw(board, shape, px, py, current, next, score, lines, level); redraw = false; }
    Thread.Sleep(10);
}

Console.SetCursorPosition(0, H + 3);
Console.CursorVisible = true;
Console.WriteLine($"Game over! Score: {score}   Lines: {lines}");
Console.WriteLine("Press any key to exit...");
if (!Console.IsInputRedirected) Console.ReadKey(true);

// ===== methods =====

// Turns piece number 0-6 into a small grid: 1 = a block, 0 = empty.
static int[,] MakeShape(int p)
{
    string[] pieces =
    {
        "....XXXX........",   // I (4x4)
        "XXXX",                // O (2x2)
        ".X.XXX...",           // T (3x3)
        ".XXXX....",           // S
        "XX..XX...",           // Z
        "X..XXX...",           // J
        "..XXXX...",           // L
    };
    string text = pieces[p];
    int n = (int)Math.Sqrt(text.Length);           // 16 -> 4, 9 -> 3, 4 -> 2
    int[,] s = new int[n, n];
    for (int i = 0; i < text.Length; i++)
        s[i / n, i % n] = text[i] == 'X' ? 1 : 0;
    return s;
}

// A brand-new piece: its grid plus the column that centers it at the top.
static (int[,], int) Spawn(int p)
{
    int[,] s = MakeShape(p);
    return (s, (W - s.GetLength(0)) / 2);
}

// Would this piece overlap a wall, the floor, or a locked block if its corner were at (px, py)?
static bool Collides(int[,] board, int[,] shape, int px, int py)
{
    int n = shape.GetLength(0);
    for (int y = 0; y < n; y++)
    {
        for (int x = 0; x < n; x++)
        {
            if (shape[y, x] == 0) continue;
            int bx = px + x, by = py + y;
            if (bx < 0 || bx >= W || by >= H) return true;
            if (board[by, bx] != 0) return true;
        }
    }
    return false;
}

// Spins the grid 90 degrees clockwise: the cell at row y, column x moves to row x, column n-1-y.
static int[,] Rotate(int[,] shape)
{
    int n = shape.GetLength(0);
    int[,] r = new int[n, n];
    for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
            r[x, n - 1 - y] = shape[y, x];
    return r;
}

// Rotates if there is room. If the spin hits a wall, try nudging the piece sideways ("wall kick").
static int[,] TryRotate(int[,] board, int[,] shape, ref int px, int py)
{
    int[,] r = Rotate(shape);
    int[] kicks = { 0, -1, 1, -2, 2 };
    for (int i = 0; i < kicks.Length; i++)
    {
        if (!Collides(board, r, px + kicks[i], py))
        {
            px += kicks[i];
            return r;
        }
    }
    return shape;                                  // no room at all: stay as we were
}

// Copies the landed piece into the board so it becomes part of the stack.
static void Lock(int[,] board, int[,] shape, int px, int py, int color)
{
    int n = shape.GetLength(0);
    for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
            if (shape[y, x] == 1) board[py + y, px + x] = color;
}

// Removes every full row, drops everything above it down, and returns how many rows were removed.
static int ClearLines(int[,] board)
{
    int cleared = 0;
    for (int y = H - 1; y >= 0; y--)
    {
        bool full = true;
        for (int x = 0; x < W; x++)
            if (board[y, x] == 0) full = false;

        if (full)
        {
            for (int row = y; row > 0; row--)
                for (int x = 0; x < W; x++)
                    board[row, x] = board[row - 1, x];
            for (int x = 0; x < W; x++) board[0, x] = 0;
            cleared++;
            y++;                                   // look at this row again: new blocks just fell into it
        }
    }
    return cleared;
}

// Builds the whole screen as one string (colored with ANSI codes) and prints it in one go.
static void Draw(int[,] board, int[,] shape, int px, int py, int current, int next, int score, int lines, int level)
{
    string[] colors = { "", "\e[96m", "\e[93m", "\e[95m", "\e[92m", "\e[91m", "\e[94m", "\e[33m" };
    const string Wall = "\e[90m██\e[0m", Reset = "\e[0m";

    int[,] view = (int[,])board.Clone();           // a copy, so the falling piece is drawn but not saved
    int n = shape.GetLength(0);
    for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
            if (shape[y, x] == 1) view[py + y, px + x] = current + 1;

    string[] panel = new string[H + 2];            // the text on the right side, one entry per screen row
    for (int i = 0; i < panel.Length; i++) panel[i] = "";
    panel[1] = "\e[96mTETRIS\e[0m";
    panel[3] = $"Score: {score}".PadRight(20);
    panel[4] = $"Lines: {lines}".PadRight(20);
    panel[5] = $"Level: {level}".PadRight(20);
    panel[7] = "Next:";
    int[,] preview = MakeShape(next);
    for (int y = 0; y < 4; y++)
    {
        string row = "";
        for (int x = 0; x < 4; x++)
        {
            bool filled = y < preview.GetLength(0) && x < preview.GetLength(0) && preview[y, x] == 1;
            row += filled ? colors[next + 1] + "██" + Reset : "  ";
        }
        panel[8 + y] = row;
    }
    panel[13] = "← →   move";
    panel[14] = "↑ / X  rotate";
    panel[15] = "↓      soft drop";
    panel[16] = "Space  hard drop";
    panel[17] = "Esc    quit";

    var sb = new StringBuilder();
    sb.Append(Wall);
    for (int x = 0; x < W; x++) sb.Append(Wall);
    sb.Append(Wall).Append("   ").AppendLine(panel[0]);
    for (int y = 0; y < H; y++)
    {
        sb.Append(Wall);
        for (int x = 0; x < W; x++)
            sb.Append(view[y, x] == 0 ? "\e[90m· \e[0m" : colors[view[y, x]] + "██" + Reset);
        sb.Append(Wall).Append("   ").AppendLine(panel[y + 1]);
    }
    sb.Append(Wall);
    for (int x = 0; x < W; x++) sb.Append(Wall);
    sb.Append(Wall).Append("   ").Append(panel[H + 1]);

    Console.SetCursorPosition(0, 0);
    Console.Write(sb.ToString());
}
