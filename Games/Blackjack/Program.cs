// Blackjack - get closer to 21 than the dealer without going over. Arrays, loops and methods.

string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
string[] suits = { "♠", "♥", "♦", "♣" };   // spade, heart, diamond, club
var random = new Random();
int wins = 0, losses = 0;
Console.OutputEncoding = System.Text.Encoding.UTF8;

do
{
    int[] deck = Shuffled(random);
    int next = 0;                                       // position of the next card to deal
    int[] player = new int[12], dealer = new int[12];   // a hand never needs more than 12 cards
    int pc = 0, dc = 0;                                 // how many cards each hand holds
    player[pc++] = deck[next++];
    dealer[dc++] = deck[next++];
    player[pc++] = deck[next++];
    dealer[dc++] = deck[next++];

    // Your turn: draw cards until you stand or reach 21.
    while (Total(player, pc) < 21)
    {
        Console.WriteLine();
        Show("Dealer", dealer, 1, ranks, suits);       // only the dealer's first card is visible
        Show("You", player, pc, ranks, suits);
        Console.Write("(h)it or (s)tand? ");
        if (ReadText() != "h") break;
        player[pc++] = deck[next++];
    }
    int you = Total(player, pc);

    // Dealer's turn: must draw until 17 or more (only if you have not gone over).
    if (you <= 21)
        while (Total(dealer, dc) < 17) dealer[dc++] = deck[next++];
    int house = Total(dealer, dc);

    Console.WriteLine();
    Show("Dealer", dealer, dc, ranks, suits);
    Show("You", player, pc, ranks, suits);
    if (you > 21) { losses++; Console.WriteLine("Bust! You went over 21."); }
    else if (house > 21 || you > house) { wins++; Console.WriteLine("You win!"); }
    else if (you < house) { losses++; Console.WriteLine("Dealer wins."); }
    else Console.WriteLine("Push: it's a tie.");
    Console.WriteLine($"Wins {wins}   Losses {losses}");
    Console.Write("\nDeal again? (y/n): ");
} while (ReadText() == "y");

// ===== methods =====

// A deck is the numbers 0-51: card % 13 is the rank, card / 13 is the suit.
static int[] Shuffled(Random random)
{
    int[] deck = new int[52];
    for (int i = 0; i < 52; i++) deck[i] = i;
    for (int i = 51; i > 0; i--)                       // swap each card with a random earlier one
    {
        int j = random.Next(i + 1);
        (deck[i], deck[j]) = (deck[j], deck[i]);
    }
    return deck;
}

// Adds up a hand. An ace counts 11, but drops to 1 while the hand would be over 21.
static int Total(int[] hand, int count)
{
    int total = 0, aces = 0;
    for (int i = 0; i < count; i++)
    {
        int rank = hand[i] % 13;                       // 0 = ace, 1-9 = cards 2-10, 10-12 = J Q K
        if (rank == 0) { total += 11; aces++; }
        else total += Math.Min(rank + 1, 10);
    }
    while (total > 21 && aces > 0) { total -= 10; aces--; }
    return total;
}

// Prints a hand like "You     K♠ 7♥   = 17". With one card shown, the total stays hidden.
static void Show(string who, int[] hand, int count, string[] ranks, string[] suits)
{
    Console.Write($"{who,-7}");
    for (int i = 0; i < count; i++)
        Console.Write($" {ranks[hand[i] % 13]}{suits[hand[i] / 13]}");
    Console.WriteLine(count >= 2 ? $"   = {Total(hand, count)}" : "   + ?");
}

static string ReadText()
{
    string? line = Console.ReadLine();
    if (line == null) Environment.Exit(0);
    return line.Trim().ToLower();
}
