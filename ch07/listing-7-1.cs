// Listing 7.1: if, else if and else
int[] scores = [95, 82, 67, 50, 49, -3];

foreach (int score in scores)
{
    string grade;
    if (score < 0 || score > 100)
    {
        grade = "invalid";
    }
    else if (score >= 90)
    {
        grade = "A";
    }
    else if (score >= 75)
    {
        grade = "B";
    }
    else if (score >= 50)
    {
        grade = "C";
    }
    else
    {
        grade = "F";
    }
    Console.WriteLine($"{score,3} -> {grade}");
}

int temperature = 31;
if (temperature > 30)
    Console.WriteLine("Hot day: a statement without braces is allowed.");
Console.WriteLine("This line always runs.");
