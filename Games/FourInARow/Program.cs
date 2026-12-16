// Four in a Row - two players drop discs; the first to line up four wins. 2D arrays, loops, methods.

const int Rows = 6, Cols = 7;
char[,] grid = new char[Rows, Cols];
for (int r = 0; r < Rows; r++)
    for (int c = 0; c < Cols; c++) grid[r, c] = '.';

char player = 'R';
int turns = 0;
string message = "";

while (true)
{
    ClearScreen();
    Draw(grid);
    Console.WriteLine(message);
    Console.Write($"\nPlayer {Name(player)}, choose a column (1-7): ");
    string? line = Console.ReadLine();
    if (line == null) return;
    if (!int.TryParse(line.Trim(), out int col) || col < 1 || col > Cols)
    {
        message = "Type a number from 1 to 7.";
        continue;
    }
    int row = Drop(grid, col - 1, player);
    if (row < 0) { message = "That column is full."; continue; }
    message = "";
    turns++;

    if (Wins(grid, row, col - 1, player))
    {
        ClearScreen();
        Draw(grid);
        Console.WriteLine($"\n{Name(player)} wins!");
        break;
    }
    if (turns == Rows * Cols)
    {
        ClearScreen();
        Draw(grid);
        Console.WriteLine("\nThe board is full: it's a draw.");
        break;
    }
    player = player == 'R' ? 'Y' : 'R';
}

// ===== methods =====

// Puts the disc in the lowest empty cell of the column. Returns its row, or -1 if the column is full.
static int Drop(char[,] g, int col, char who)
{
    for (int r = Rows - 1; r >= 0; r--)
        if (g[r, col] == '.') { g[r, col] = who; return r; }
    return -1;
}

// Checks the four lines through the new disc: across, down, and both diagonals.
static bool Wins(char[,] g, int row, int col, char who)
{
    int[] dr = { 0, 1, 1, 1 };
    int[] dc = { 1, 0, 1, -1 };
    for (int d = 0; d < 4; d++)
    {
        int count = 1 + Count(g, row, col, dr[d], dc[d], who) + Count(g, row, col, -dr[d], -dc[d], who);
        if (count >= 4) return true;
    }
    return false;
}

// Counts matching discs in one direction, starting next to (row, col).
static int Count(char[,] g, int row, int col, int dr, int dc, char who)
{
    int n = 0;
    int r = row + dr, c = col + dc;
    while (r >= 0 && r < Rows && c >= 0 && c < Cols && g[r, c] == who)
    {
        n++;
        r += dr;
        c += dc;
    }
    return n;
}

static string Name(char who)
{
    return who == 'R' ? "\e[91mRed\e[0m" : "\e[93mYellow\e[0m";
}

static void Draw(char[,] g)
{
    Console.WriteLine("FOUR IN A ROW\n");
    for (int r = 0; r < Rows; r++)
    {
        Console.Write("|");
        for (int c = 0; c < Cols; c++)
            Console.Write(g[r, c] == 'R' ? " \e[91mO\e[0m" : g[r, c] == 'Y' ? " \e[93mO\e[0m" : " .");
        Console.WriteLine(" |");
    }
    Console.WriteLine("+---------------+");
    Console.WriteLine("  1 2 3 4 5 6 7");
}

static void ClearScreen()
{
    if (!Console.IsOutputRedirected) Console.Clear();
}
