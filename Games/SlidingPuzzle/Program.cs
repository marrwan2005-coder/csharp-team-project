// Sliding Puzzle - put the tiles 1-15 back in order. Arrow keys slide a tile into the gap, Esc quits.

const int N = 4;
int[,] grid = new int[N, N];                    // 0 = the empty gap
for (int i = 0; i < N * N; i++) grid[i / N, i % N] = (i + 1) % (N * N);   // 1..15, then 0
int gr = N - 1, gc = N - 1;                     // where the gap is
var random = new Random();

// Shuffle by making 300 random legal moves, so the puzzle can always be solved.
int[] dr = { -1, 1, 0, 0 }, dc = { 0, 0, -1, 1 };
for (int i = 0; i < 300; i++)
{
    int d = random.Next(4);
    Slide(grid, ref gr, ref gc, dr[d], dc[d]);
}
int moves = 0;

Console.CursorVisible = false;
Console.Clear();
while (!Solved(grid))
{
    Draw(grid, moves);
    ConsoleKey key = Console.ReadKey(true).Key;
    if (key == ConsoleKey.Escape) break;
    // The arrow says which way a TILE moves, so the gap moves the opposite way.
    bool moved = false;
    if (key == ConsoleKey.UpArrow) moved = Slide(grid, ref gr, ref gc, 1, 0);
    if (key == ConsoleKey.DownArrow) moved = Slide(grid, ref gr, ref gc, -1, 0);
    if (key == ConsoleKey.LeftArrow) moved = Slide(grid, ref gr, ref gc, 0, 1);
    if (key == ConsoleKey.RightArrow) moved = Slide(grid, ref gr, ref gc, 0, -1);
    if (moved) moves++;
}

Draw(grid, moves);
Console.CursorVisible = true;
Console.WriteLine(Solved(grid) ? $"\nSolved in {moves} moves!" : "\nBye!");

// ===== methods =====

// Moves the gap by (dr, dc) by swapping it with the tile there. Returns false at the edge.
static bool Slide(int[,] g, ref int gr, ref int gc, int dr, int dc)
{
    int r = gr + dr, c = gc + dc;
    if (r < 0 || r >= N || c < 0 || c >= N) return false;
    g[gr, gc] = g[r, c];
    g[r, c] = 0;
    gr = r;
    gc = c;
    return true;
}

// Solved when the squares hold 1, 2, 3 ... 15 in reading order.
static bool Solved(int[,] g)
{
    for (int i = 0; i < N * N - 1; i++)
        if (g[i / N, i % N] != i + 1) return false;
    return true;
}

static void Draw(int[,] g, int moves)
{
    Console.SetCursorPosition(0, 0);
    Console.WriteLine($"SLIDING PUZZLE   moves: {moves}   (arrows slide, Esc quits)\n");
    for (int r = 0; r < N; r++)
    {
        for (int c = 0; c < N; c++)
        {
            int v = g[r, c];
            string color = v == r * N + c + 1 ? "\e[92m" : "\e[97m";   // green = already in place
            Console.Write(v == 0 ? "    " : $"{color}{v,3}\e[0m ");
        }
        Console.WriteLine("\n");
    }
}
