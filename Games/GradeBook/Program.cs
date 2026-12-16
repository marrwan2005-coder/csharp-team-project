// Student GradeBook: enter your courses, get letter grades, semester GPA and a report card.

// Make an empty list that will hold the name of each course.
var names = new List<string>();
// Make an empty list that will hold the score (0-100) of each course.
var scores = new List<double>();
// Make an empty list that will hold the credit hours of each course.
var credits = new List<int>();

// Switch the text color to cyan so the title stands out.
Console.ForegroundColor = ConsoleColor.Cyan;
// Print the program title on the screen.
Console.WriteLine("=== Student GradeBook ===");
// Put the text color back to the normal color.
Console.ResetColor();

// Ask how many courses (1 to 15) and turn the answer into a whole number with (int).
int count = (int)ReadNumber("How many courses this semester? ", 1, 15);

// Loop once for each course, counting i from 1 up to the number of courses.
for (int i = 1; i <= count; i++)
// Start of the loop that reads one course at a time.
{
    // Print a blank line, then the course number, so each course is easy to see.
    Console.WriteLine($"\nCourse {i}");
    // Ask for the course name without moving to a new line.
    Console.Write("  Name: ");
    // Read what the user typed, cut off extra spaces, and use "" if nothing came back.
    string name = Console.ReadLine()?.Trim() ?? "";
    // Save the name, or a made-up name like "Course 2" if the user left it empty.
    names.Add(name == "" ? $"Course {i}" : name);
    // Ask for the score (0 to 100) and save it in the scores list.
    scores.Add(ReadNumber("  Score (0-100): ", 0, 100));
    // Ask for the credit hours (1 to 6), turn it into a whole number and save it.
    credits.Add((int)ReadNumber("  Credit hours (1-6): ", 1, 6));
// End of the loop that reads the courses.
}

// Report card
// Print an empty line to leave some space before the table.
Console.WriteLine();
// Switch the text color to cyan for the table heading.
Console.ForegroundColor = ConsoleColor.Cyan;
// Print the column titles; the numbers set each column's width (minus means line up on the left).
Console.WriteLine($"{"Course",-20}{"Score",7}{"Hours",7}{"Grade",7}{"Points",8}");
// Print a line made of 49 dashes under the heading.
Console.WriteLine(new string('-', 49));
// Put the text color back to normal.
Console.ResetColor();

// Start the running total of grade points at 0.
double totalPoints = 0;
// Start the running total of credit hours at 0.
int totalHours = 0;
// Loop over every course; i starts at 0 because list positions start at 0.
for (int i = 0; i < count; i++)
// Start of the loop that prints one row of the report card.
{
    // Turn this course's score into a letter grade and its grade points.
    var (grade, points) = GetGrade(scores[i]);
    // Add the points times the hours, so bigger courses count more.
    totalPoints += points * credits[i];
    // Add this course's hours to the total hours.
    totalHours += credits[i];

    // Print the course name, score and hours in their columns on the same line.
    Console.Write($"{names[i],-20}{scores[i],7:0.#}{credits[i],7}");
    // Pick a color for the grade: green is good, yellow is okay, red is low.
    Console.ForegroundColor = GradeColor(points);
    // Print the letter grade in that color.
    Console.Write($"{grade,7}");
    // Put the text color back to normal.
    Console.ResetColor();
    // Print the grade points with one decimal place and end the line.
    Console.WriteLine($"{points,8:0.0}");
// End of the loop that prints the report card rows.
}

// Work out the GPA by dividing all the grade points by all the hours.
double gpa = totalPoints / totalHours; // weighted: a 4-hour course counts more than a 1-hour one
// Print another line of 49 dashes under the table.
Console.WriteLine(new string('-', 49));
// Pick the text color based on how good the GPA is.
Console.ForegroundColor = GradeColor(gpa);
// Print the GPA with two decimal places and the total hours.
Console.WriteLine($"Semester GPA: {gpa:0.00}  ({totalHours} hours)");
// Print a short message about the student's standing for this GPA.
Console.WriteLine(Standing(gpa));
// Put the text color back to normal before the program ends.
Console.ResetColor();

// Keeps asking until the user types a valid number in range.
// Method that takes the question, the smallest and the biggest allowed number, and gives back the number.
static double ReadNumber(string prompt, double min, double max)
// Start of the ReadNumber method.
{
    // Loop forever; the only way out is the return below when the input is good.
    while (true)
    // Start of the loop that keeps asking.
    {
        // Show the question to the user.
        Console.Write(prompt);
        // Check the text is a number and that it is between min and max.
        if (double.TryParse(Console.ReadLine(), out double value) && value >= min && value <= max)
            // The number is good, so send it back and leave the method.
            return value;
        // The input was bad, so switch the text color to red.
        Console.ForegroundColor = ConsoleColor.Red;
        // Tell the user which numbers are allowed.
        Console.WriteLine($"  Please enter a number from {min} to {max}.");
        // Put the text color back to normal before asking again.
        Console.ResetColor();
    // End of the loop that keeps asking.
    }
// End of the ReadNumber method.
}

// Grading scale: score to letter grade and grade points.
// Method that takes a score and gives back two things: the letter grade and its points.
static (string Grade, double Points) GetGrade(double score)
// Start of the GetGrade method.
{
    // 97 or more gets an A+ worth 4.0 points.
    if (score >= 97) return ("A+", 4.0);
    // 93 or more (but below 97) gets an A worth 4.0 points.
    if (score >= 93) return ("A", 4.0);
    // 89 or more (but below 93) gets an A- worth 3.7 points.
    if (score >= 89) return ("A-", 3.7);
    // 84 or more (but below 89) gets a B+ worth 3.3 points.
    if (score >= 84) return ("B+", 3.3);
    // 80 or more (but below 84) gets a B worth 3.0 points.
    if (score >= 80) return ("B", 3.0);
    // 76 or more (but below 80) gets a B- worth 2.7 points.
    if (score >= 76) return ("B-", 2.7);
    // 73 or more (but below 76) gets a C+ worth 2.3 points.
    if (score >= 73) return ("C+", 2.3);
    // 70 or more (but below 73) gets a C worth 2.0 points.
    if (score >= 70) return ("C", 2.0);
    // 67 or more (but below 70) gets a C- worth 1.7 points.
    if (score >= 67) return ("C-", 1.7);
    // 64 or more (but below 67) gets a D+ worth 1.3 points.
    if (score >= 64) return ("D+", 1.3);
    // 60 or more (but below 64) gets a D worth 1.0 point.
    if (score >= 60) return ("D", 1.0);
    // Anything below 60 is an F worth 0 points.
    return ("F", 0.0);
// End of the GetGrade method.
}

// Picks a text color for a grade: green for good, yellow for okay, red for low.
// Method that takes grade points and gives back a console color; => means it is one short expression.
static ConsoleColor GradeColor(double points) =>
    // 3.0 or more is green, 2.0 or more is yellow, anything lower is red.
    points >= 3.0 ? ConsoleColor.Green : points >= 2.0 ? ConsoleColor.Yellow : ConsoleColor.Red;

// Turns a GPA into a short message about how the student is doing.
// Method that takes the GPA and gives back a message as text.
static string Standing(double gpa)
// Start of the Standing method.
{
    // A GPA of 3.5 or more puts the student on the Dean's List.
    if (gpa >= 3.5) return "Dean's List - excellent work!";
    // A GPA of 2.0 or more means the student is in good standing.
    if (gpa >= 2.0) return "Good standing.";
    // Anything lower gets a warning message.
    return "Academic warning - time to hit the books.";
// End of the Standing method.
}
