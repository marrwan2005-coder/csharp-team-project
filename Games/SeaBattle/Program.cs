// Sea Battle - find and sink the computer's hidden ships before you run out of shots. 2D arrays, loops, methods.

const int N = 8, Shots = 35;
int[] shipSizes = { 4, 3, 3, 2 };
var random = new Random();

bool[,] ship = new bool[N, N];          // true where a part of a ship is hidden
char[,] view = new char[N, N];          // what you see: '.' unknown, 'o' miss, 'X' hit
for (int r = 0; r < N; r++)
    for (int c = 0; c < N; c++) view[r, c] = '.';
for (int i = 0; i < shipSizes.Length; i++) PlaceShip(ship, shipSizes[i], random);

int left = 0;                           // ship parts not hit yet
for (int i = 0; i < shipSizes.Length; i++) left += shipSizes[i];
int shots = Shots;
string message = "Shoot by typing a letter and a number, like B5.";

while (shots > 0 && left > 0)
{
    ClearScreen();
    Draw(view);
    Console.WriteLine($"\nShots left: {shots}   Ship parts left: {left}");
    Console.WriteLine(message);
    Console.Write("Target: ");
    string? line = Console.ReadLine();
    if (line == null) return;
    if (!ParseTarget(line.Trim().ToUpper(), out int row, out int col))
    {
        message = "Use a letter A-H and a number 1-8, like C3.";
        continue;
    }
    if (view[row, col] != '.') { message = "You already shot there."; continue; }
    shots--;
    if (ship[row, col]) { view[row, col] = 'X'; left--; message = "HIT!"; }
    else { view[row, col] = 'o'; message = "Miss."; }
}

for (int r = 0; r < N; r++)               // uncover the ship parts you never found
    for (int c = 0; c < N; c++)
        if (ship[r, c] && view[r, c] == '.') view[r, c] = 'S';
ClearScreen();
Draw(view);
Console.WriteLine(left == 0 ? "\nYou sank the whole fleet!" : "\nOut of shots. S marks the ship parts you missed.");

// ===== methods =====

// Tries random spots until the whole ship fits on open water, then marks it.
static void PlaceShip(bool[,] ship, int size, Random random)
{
    while (true)
    {
        bool across = random.Next(2) == 0;
        int r = random.Next(across ? N : N - size + 1);
        int c = random.Next(across ? N - size + 1 : N);
        bool free = true;
        for (int k = 0; k < size; k++)
            if (ship[across ? r : r + k, across ? c + k : c]) free = false;
        if (!free) continue;
        for (int k = 0; k < size; k++)
            ship[across ? r : r + k, across ? c + k : c] = true;
        return;
    }
}

// Turns text like "B5" into row 1, column 4. Returns false if it is not a square on the board.
static bool ParseTarget(string text, out int row, out int col)
{
    row = -1;
    col = -1;
    if (text.Length != 2) return false;
    row = text[0] - 'A';
    col = text[1] - '1';
    return row >= 0 && row < N && col >= 0 && col < N;
}

static void Draw(char[,] view)
{
    Console.WriteLine("SEA BATTLE\n");
    Console.WriteLine("   1 2 3 4 5 6 7 8");
    for (int r = 0; r < N; r++)
    {
        Console.Write($" {(char)('A' + r)}");
        for (int c = 0; c < N; c++)
        {
            char ch = view[r, c];
            string color = ch == 'X' ? "\e[91m" : ch == 'o' ? "\e[94m" : ch == 'S' ? "\e[93m" : "\e[90m";
            Console.Write($" {color}{ch}\e[0m");
        }
        Console.WriteLine();
    }
}

static void ClearScreen()
{
    if (!Console.IsOutputRedirected) Console.Clear();
}
