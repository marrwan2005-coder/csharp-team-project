// Student GradeBook: enter your courses, get letter grades, semester GPA and a report card.

var names = new List<string>();
var scores = new List<double>();
var credits = new List<int>();

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("=== Student GradeBook ===");
Console.ResetColor();

int count = (int)ReadNumber("How many courses this semester? ", 1, 15);

for (int i = 1; i <= count; i++)
{
    Console.WriteLine($"\nCourse {i}");
    Console.Write("  Name: ");
    string name = Console.ReadLine()?.Trim() ?? "";
    names.Add(name == "" ? $"Course {i}" : name);
    scores.Add(ReadNumber("  Score (0-100): ", 0, 100));
    credits.Add((int)ReadNumber("  Credit hours (1-6): ", 1, 6));
}

// Report card
Console.WriteLine();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine($"{"Course",-20}{"Score",7}{"Hours",7}{"Grade",7}{"Points",8}");
Console.WriteLine(new string('-', 49));
Console.ResetColor();

double totalPoints = 0;
int totalHours = 0;
for (int i = 0; i < count; i++)
{
    var (grade, points) = GetGrade(scores[i]);
    totalPoints += points * credits[i];
    totalHours += credits[i];

    Console.Write($"{names[i],-20}{scores[i],7:0.#}{credits[i],7}");
    Console.ForegroundColor = GradeColor(points);
    Console.Write($"{grade,7}");
    Console.ResetColor();
    Console.WriteLine($"{points,8:0.0}");
}

double gpa = totalPoints / totalHours; // weighted: a 4-hour course counts more than a 1-hour one
Console.WriteLine(new string('-', 49));
Console.ForegroundColor = GradeColor(gpa);
Console.WriteLine($"Semester GPA: {gpa:0.00}  ({totalHours} hours)");
Console.WriteLine(Standing(gpa));
Console.ResetColor();

// Keeps asking until the user types a valid number in range.
static double ReadNumber(string prompt, double min, double max)
{
    while (true)
    {
        Console.Write(prompt);
        if (double.TryParse(Console.ReadLine(), out double value) && value >= min && value <= max)
            return value;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  Please enter a number from {min} to {max}.");
        Console.ResetColor();
    }
}

// Grading scale: score to letter grade and grade points.
static (string Grade, double Points) GetGrade(double score)
{
    if (score >= 97) return ("A+", 4.0);
    if (score >= 93) return ("A", 4.0);
    if (score >= 89) return ("A-", 3.7);
    if (score >= 84) return ("B+", 3.3);
    if (score >= 80) return ("B", 3.0);
    if (score >= 76) return ("B-", 2.7);
    if (score >= 73) return ("C+", 2.3);
    if (score >= 70) return ("C", 2.0);
    if (score >= 67) return ("C-", 1.7);
    if (score >= 64) return ("D+", 1.3);
    if (score >= 60) return ("D", 1.0);
    return ("F", 0.0);
}

static ConsoleColor GradeColor(double points) =>
    points >= 3.0 ? ConsoleColor.Green : points >= 2.0 ? ConsoleColor.Yellow : ConsoleColor.Red;

static string Standing(double gpa)
{
    if (gpa >= 3.5) return "Dean's List - excellent work!";
    if (gpa >= 2.0) return "Good standing.";
    return "Academic warning - time to hit the books.";
}
