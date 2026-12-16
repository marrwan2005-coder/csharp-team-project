// Meteor Dodge - steer left and right to dodge falling meteors. It gets faster as you go. Esc quits.
// Bring in System.Text so we can use StringBuilder to build the screen picture.
using System.Text;

// Fixed board size: 24 columns wide and 18 rows tall.
const int W = 24, H = 18;
// Make a random number maker for placing meteors.
var random = new Random();
// Two arrays of 60 spots each: mx holds each meteor's column, my holds its row.
int[] mx = new int[60], my = new int[60];     // positions of up to 60 meteors
// No meteors are falling at the start.
int count = 0;                                // how many meteors are falling right now
// Start the ship in the middle column.
int px = W / 2;                               // the ship's column (it lives on the bottom row)
// The score starts at 0.
int score = 0;
// The ship starts alive; this becomes false when the game ends.
bool alive = true;

// Hide the blinking cursor so it does not flicker over the game.
Console.CursorVisible = false;
// Wipe the console clean before the game starts.
Console.Clear();
// Keep running frames while the ship is alive.
while (alive)
// Start of the main game loop; each pass is one frame.
{
    // 1. Read every key pressed since the last frame.
    // Loop while there are key presses waiting, so none are missed.
    while (Console.KeyAvailable)
    // Start of the key-reading loop.
    {
        // Read the next key without showing it on the screen (true = hide it).
        ConsoleKey key = Console.ReadKey(true).Key;
        // Esc ends the game by setting alive to false.
        if (key == ConsoleKey.Escape) alive = false;
        // Left arrow or A moves the ship one column left, if it is not already at the edge.
        if ((key == ConsoleKey.LeftArrow || key == ConsoleKey.A) && px > 0) px--;
        // Right arrow or D moves the ship one column right, if it is not at the last column (W - 1).
        if ((key == ConsoleKey.RightArrow || key == ConsoleKey.D) && px < W - 1) px++;
    // End of the key-reading loop.
    }

    // 2. Move every meteor down one row. One that falls off the bottom scores a point.
    // Loop backwards from the last meteor to the first, so removing one does not skip another.
    for (int i = count - 1; i >= 0; i--)
    // Start of the meteor-moving loop.
    {
        // Move this meteor down one row.
        my[i]++;
        // If the meteor is on the ship's row and column, the ship is hit and the game ends.
        if (my[i] == H - 1 && mx[i] == px) alive = false;          // it hit the ship
        // Check if the meteor has fallen past the bottom of the board.
        if (my[i] >= H)
        // Start of the block that removes a meteor that fell off.
        {
            // Copy the last meteor's column into this spot.
            mx[i] = mx[count - 1];                                  // remove it by moving the
            // Copy the last meteor's row into this spot too.
            my[i] = my[count - 1];                                  // last meteor into its place
            // There is now one fewer meteor in the list.
            count--;
            // Dodging a meteor gives one point.
            score++;
        // End of the meteor-removing block.
        }
    // End of the meteor-moving loop.
    }

    // 3. Maybe start a new meteor at the top. The chance grows with the score.
    // If there is room in the arrays, roll 0-99 and add a meteor if it is below 30 plus score/5.
    if (count < mx.Length && random.Next(100) < 30 + score / 5)
    // Start of the block that adds a new meteor.
    {
        // Put the new meteor in a random column from 0 to W - 1.
        mx[count] = random.Next(W);
        // Put the new meteor on the top row (row 0).
        my[count] = 0;
        // There is now one more meteor in the list.
        count++;
    // End of the new-meteor block.
    }

    // Draw the meteors, the ship and the score on the screen.
    Draw(mx, my, count, px, score);
    // Wait between frames: 120 ms minus the score, but never less than 40 ms, so it speeds up.
    Thread.Sleep(Math.Max(40, 120 - score));
// End of the main game loop.
}

// Move the cursor to a spot below the board to print the final message.
Console.SetCursorPosition(0, H + 3);
// Show the cursor again now that the game is over.
Console.CursorVisible = true;
// Print the final message with how many meteors were dodged.
Console.WriteLine($"Game over! You dodged {score} meteors.");

// ===== methods =====

// Draws the whole game screen: title line, borders, meteors and the ship.
// Method that takes the meteor arrays, meteor count, ship column and score, and gives back nothing.
static void Draw(int[] mx, int[] my, int count, int px, int score)
// Start of the Draw method.
{
    // Make a 2D true/false map of the board; true will mean a meteor is on that square.
    bool[,] rock = new bool[H, W];
    // Loop over every falling meteor and mark its square as true on the map.
    for (int i = 0; i < count; i++) rock[my[i], mx[i]] = true;

    // Make a StringBuilder to build the whole screen as one piece of text.
    var sb = new StringBuilder();
    // Add the title line with the score.
    sb.AppendLine($"METEOR DODGE   score: {score}   (left/right, Esc quits)");
    // Add the top border: a plus, W dashes, and another plus.
    sb.AppendLine("+" + new string('-', W) + "+");
    // Loop over every row of the board, top to bottom.
    for (int y = 0; y < H; y++)
    // Start of the row loop.
    {
        // Add the left wall of this row.
        sb.Append('|');
        // Loop over every column in this row, left to right.
        for (int x = 0; x < W; x++)
        // Start of the column loop.
        {
            // If this is the ship's square on the bottom row, draw a cyan "A".
            if (y == H - 1 && x == px) sb.Append("\e[96mA\e[0m");
            // Otherwise, if a meteor is here, draw a red "*".
            else if (rock[y, x]) sb.Append("\e[91m*\e[0m");
            // Otherwise the square is empty, so draw a space.
            else sb.Append(' ');
        // End of the column loop.
        }
        // Add the right wall and move to a new line.
        sb.AppendLine("|");
    // End of the row loop.
    }
    // Add the bottom border, the same as the top one.
    sb.AppendLine("+" + new string('-', W) + "+");
    // Move the cursor to the top-left corner so the new picture draws over the old one.
    Console.SetCursorPosition(0, 0);
    // Print the whole picture in one go so it does not flicker.
    Console.Write(sb.ToString());
// End of the Draw method.
}
