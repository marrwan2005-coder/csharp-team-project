// Blackjack - get closer to 21 than the dealer without going over. Arrays, loops and methods.

// An array of the 13 card ranks: ace, 2 to 10, jack, queen and king.
string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
// An array of the 4 suit symbols.
string[] suits = { "♠", "♥", "♦", "♣" };   // spade, heart, diamond, club
// Create a random number maker, used to shuffle the deck.
var random = new Random();
// Keep score: how many hands the player has won and lost so far.
int wins = 0, losses = 0;
// Use UTF-8 text so the suit symbols print correctly.
Console.OutputEncoding = System.Text.Encoding.UTF8;

// A do-while loop: deal one hand first, then ask about dealing again.
do
// Start of the loop that plays one hand.
{
    // Get a freshly shuffled deck of 52 cards (stored as the numbers 0-51).
    int[] deck = Shuffled(random);
    // Start dealing from the top of the deck (index 0).
    int next = 0;                                       // position of the next card to deal
    // Make two arrays to hold the cards in the player's hand and the dealer's hand.
    int[] player = new int[12], dealer = new int[12];   // a hand never needs more than 12 cards
    // Both hands start empty: pc counts the player's cards, dc counts the dealer's.
    int pc = 0, dc = 0;                                 // how many cards each hand holds
    // Give the player the next card, then move both counters on by one (that is what ++ does).
    player[pc++] = deck[next++];
    // Give the dealer the next card the same way.
    dealer[dc++] = deck[next++];
    // Give the player a second card.
    player[pc++] = deck[next++];
    // Give the dealer a second card.
    dealer[dc++] = deck[next++];

    // Your turn: draw cards until you stand or reach 21.
    // Keep offering cards while the player's total is under 21.
    while (Total(player, pc) < 21)
    // Start of the player's turn loop.
    {
        // Print an empty line to space things out.
        Console.WriteLine();
        // Show the dealer's hand, but only 1 card of it.
        Show("Dealer", dealer, 1, ranks, suits);       // only the dealer's first card is visible
        // Show all of the player's cards and their total.
        Show("You", player, pc, ranks, suits);
        // Ask the player to hit (take a card) or stand (stop).
        Console.Write("(h)it or (s)tand? ");
        // Any answer other than "h" means stand, so leave the loop.
        if (ReadText() != "h") break;
        // The player hits: put the next card into their hand.
        player[pc++] = deck[next++];
    // End of the player's turn loop.
    }
    // Work out the player's final total.
    int you = Total(player, pc);

    // Dealer's turn: must draw until 17 or more (only if you have not gone over).
    // The dealer only plays if the player has not gone over 21.
    if (you <= 21)
        // While the dealer's total is under 17, the dealer takes the next card.
        while (Total(dealer, dc) < 17) dealer[dc++] = deck[next++];
    // Work out the dealer's final total.
    int house = Total(dealer, dc);

    // Print an empty line to space things out.
    Console.WriteLine();
    // Now show all of the dealer's cards and the total.
    Show("Dealer", dealer, dc, ranks, suits);
    // Show all of the player's cards and the total again.
    Show("You", player, pc, ranks, suits);
    // Over 21 is a bust: the player loses, so add one to losses.
    if (you > 21) { losses++; Console.WriteLine("Bust! You went over 21."); }
    // If the dealer went over 21 or the player is higher, the player wins: add one to wins.
    else if (house > 21 || you > house) { wins++; Console.WriteLine("You win!"); }
    // If the dealer is higher, the dealer wins: add one to losses.
    else if (you < house) { losses++; Console.WriteLine("Dealer wins."); }
    // Otherwise the totals are equal: a tie, called a push.
    else Console.WriteLine("Push: it's a tie.");
    // Print the running score.
    Console.WriteLine($"Wins {wins}   Losses {losses}");
    // Ask if the player wants another hand.
    Console.Write("\nDeal again? (y/n): ");
// End of the loop: deal again only if the answer is "y".
} while (ReadText() == "y");

// ===== methods =====

// A deck is the numbers 0-51: card % 13 is the rank, card / 13 is the suit.
// Shuffled takes the random maker and gives back an int array holding a shuffled deck.
static int[] Shuffled(Random random)
// Start of the Shuffled method.
{
    // Make an array with room for 52 cards.
    int[] deck = new int[52];
    // Fill it in order: card 0 in spot 0, card 1 in spot 1, up to card 51.
    for (int i = 0; i < 52; i++) deck[i] = i;
    // Go backwards from the last card (index 51) down to the second card (index 1).
    for (int i = 51; i > 0; i--)                       // swap each card with a random earlier one
    // Start of the shuffle loop.
    {
        // Pick a random spot from 0 to i (Next(i + 1) never gives i + 1 itself).
        int j = random.Next(i + 1);
        // Swap the two cards in spots i and j.
        (deck[i], deck[j]) = (deck[j], deck[i]);
    // End of the shuffle loop.
    }
    // Give back the shuffled deck.
    return deck;
// End of the Shuffled method.
}

// Adds up a hand. An ace counts 11, but drops to 1 while the hand would be over 21.
// Total takes a hand and how many cards it holds, and gives back the hand's score.
static int Total(int[] hand, int count)
// Start of the Total method.
{
    // Start the score at 0, and start the count of aces at 0.
    int total = 0, aces = 0;
    // Go through each card in the hand.
    for (int i = 0; i < count; i++)
    // Start of the loop over the cards.
    {
        // The remainder after dividing by 13 gives the card's rank (0 to 12).
        int rank = hand[i] % 13;                       // 0 = ace, 1-9 = cards 2-10, 10-12 = J Q K
        // An ace counts 11 at first, and is added to the count of aces.
        if (rank == 0) { total += 11; aces++; }
        // Any other card counts rank + 1, but J, Q and K are capped at 10.
        else total += Math.Min(rank + 1, 10);
    // End of the loop over the cards.
    }
    // While over 21 and an ace still counts 11, take off 10 so that ace counts 1 instead.
    while (total > 21 && aces > 0) { total -= 10; aces--; }
    // Give back the hand's score.
    return total;
// End of the Total method.
}

// Prints a hand like "You     K♠ 7♥   = 17". With one card shown, the total stays hidden.
// Show takes a name, a hand, how many cards to show, and the rank and suit arrays; it returns nothing.
static void Show(string who, int[] hand, int count, string[] ranks, string[] suits)
// Start of the Show method.
{
    // Print the name padded to 7 characters wide so the cards line up.
    Console.Write($"{who,-7}");
    // Go through each card that should be shown.
    for (int i = 0; i < count; i++)
        // Print the card: % 13 picks its rank, / 13 picks its suit.
        Console.Write($" {ranks[hand[i] % 13]}{suits[hand[i] / 13]}");
    // With 2 or more cards shown print the total; with only 1 card print "+ ?" to keep it hidden.
    Console.WriteLine(count >= 2 ? $"   = {Total(hand, count)}" : "   + ?");
// End of the Show method.
}

// Reads one answer from the player, tidied up so it is easy to compare.
// ReadText takes nothing and gives back the typed text, trimmed and in lowercase.
static string ReadText()
// Start of the ReadText method.
{
    // Read a line of text; the ? means it can be null if input has ended.
    string? line = Console.ReadLine();
    // If there is no more input (null), close the whole program.
    if (line == null) Environment.Exit(0);
    // Remove spaces at both ends, make it lowercase, and give it back.
    return line.Trim().ToLower();
// End of the ReadText method.
}
