// Tic-Tac-Toe - you (X) against the computer (O). Arrays, loops and methods.

char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
var random = new Random();
char turn = 'X';
int moves = 0;

while (true)
{
    ClearScreen();
    Draw(board);
    if (turn == 'X')
    {
        Console.Write("\nYour move (1-9): ");
        string? line = Console.ReadLine();
        if (line == null) return;
        if (!int.TryParse(line.Trim(), out int cell) || cell < 1 || cell > 9 || !IsFree(board, cell - 1))
            continue;                               // not a free square: just ask again
        board[cell - 1] = 'X';
    }
    else
    {
        board[ComputerMove(board, random)] = 'O';
    }
    moves++;

    if (HasWon(board, turn) || moves == 9) break;
    turn = turn == 'X' ? 'O' : 'X';
}

ClearScreen();
Draw(board);
if (HasWon(board, 'X')) Console.WriteLine("\nYou win!");
else if (HasWon(board, 'O')) Console.WriteLine("\nThe computer wins.");
else Console.WriteLine("\nIt's a draw.");

// ===== methods =====

static bool IsFree(char[] b, int i)
{
    return b[i] != 'X' && b[i] != 'O';
}

// True if `who` owns a whole row, column or diagonal.
static bool HasWon(char[] b, char who)
{
    int[,] lines = { { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },     // rows
                     { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },     // columns
                     { 0, 4, 8 }, { 2, 4, 6 } };                // diagonals
    for (int i = 0; i < 8; i++)
        if (b[lines[i, 0]] == who && b[lines[i, 1]] == who && b[lines[i, 2]] == who) return true;
    return false;
}

// Win if possible, else block the player, else take the centre, else any free square.
static int ComputerMove(char[] b, Random random)
{
    char[] order = { 'O', 'X' };                    // first look for O's win, then X's threat
    for (int k = 0; k < 2; k++)
        for (int i = 0; i < 9; i++)
        {
            if (!IsFree(b, i)) continue;
            char old = b[i];
            b[i] = order[k];                        // try the square...
            bool wins = HasWon(b, order[k]);
            b[i] = old;                             // ...and put it back
            if (wins) return i;
        }
    if (IsFree(b, 4)) return 4;
    while (true)
    {
        int i = random.Next(9);
        if (IsFree(b, i)) return i;
    }
}

static void Draw(char[] b)
{
    Console.WriteLine("TIC-TAC-TOE   you = X, computer = O\n");
    for (int r = 0; r < 3; r++)
    {
        Console.WriteLine($" {Paint(b[r * 3])} | {Paint(b[r * 3 + 1])} | {Paint(b[r * 3 + 2])}");
        if (r < 2) Console.WriteLine("---+---+---");
    }
}

// X in cyan, O in yellow, free square numbers in grey.
static string Paint(char c)
{
    string color = c == 'X' ? "\e[96m" : c == 'O' ? "\e[93m" : "\e[90m";
    return color + c + "\e[0m";
}

static void ClearScreen()
{
    if (!Console.IsOutputRedirected) Console.Clear();
}
