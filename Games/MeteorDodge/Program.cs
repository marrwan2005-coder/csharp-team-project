// Meteor Dodge - steer left and right to dodge falling meteors. It gets faster as you go. Esc quits.
using System.Text;

const int W = 24, H = 18;
var random = new Random();
int[] mx = new int[60], my = new int[60];     // positions of up to 60 meteors
int count = 0;                                // how many meteors are falling right now
int px = W / 2;                               // the ship's column (it lives on the bottom row)
int score = 0;
bool alive = true;

Console.CursorVisible = false;
Console.Clear();
while (alive)
{
    // 1. Read every key pressed since the last frame.
    while (Console.KeyAvailable)
    {
        ConsoleKey key = Console.ReadKey(true).Key;
        if (key == ConsoleKey.Escape) alive = false;
        if ((key == ConsoleKey.LeftArrow || key == ConsoleKey.A) && px > 0) px--;
        if ((key == ConsoleKey.RightArrow || key == ConsoleKey.D) && px < W - 1) px++;
    }

    // 2. Move every meteor down one row. One that falls off the bottom scores a point.
    for (int i = count - 1; i >= 0; i--)
    {
        my[i]++;
        if (my[i] == H - 1 && mx[i] == px) alive = false;          // it hit the ship
        if (my[i] >= H)
        {
            mx[i] = mx[count - 1];                                  // remove it by moving the
            my[i] = my[count - 1];                                  // last meteor into its place
            count--;
            score++;
        }
    }

    // 3. Maybe start a new meteor at the top. The chance grows with the score.
    if (count < mx.Length && random.Next(100) < 30 + score / 5)
    {
        mx[count] = random.Next(W);
        my[count] = 0;
        count++;
    }

    Draw(mx, my, count, px, score);
    Thread.Sleep(Math.Max(40, 120 - score));
}

Console.SetCursorPosition(0, H + 3);
Console.CursorVisible = true;
Console.WriteLine($"Game over! You dodged {score} meteors.");

// ===== methods =====

static void Draw(int[] mx, int[] my, int count, int px, int score)
{
    bool[,] rock = new bool[H, W];
    for (int i = 0; i < count; i++) rock[my[i], mx[i]] = true;

    var sb = new StringBuilder();
    sb.AppendLine($"METEOR DODGE   score: {score}   (left/right, Esc quits)");
    sb.AppendLine("+" + new string('-', W) + "+");
    for (int y = 0; y < H; y++)
    {
        sb.Append('|');
        for (int x = 0; x < W; x++)
        {
            if (y == H - 1 && x == px) sb.Append("\e[96mA\e[0m");
            else if (rock[y, x]) sb.Append("\e[91m*\e[0m");
            else sb.Append(' ');
        }
        sb.AppendLine("|");
    }
    sb.AppendLine("+" + new string('-', W) + "+");
    Console.SetCursorPosition(0, 0);
    Console.Write(sb.ToString());
}
