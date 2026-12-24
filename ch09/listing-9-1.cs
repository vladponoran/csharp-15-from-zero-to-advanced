// Listing 9.1: declaring, calling and returning values
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double area = CircleArea(2.5);                 // the result is stored
Console.WriteLine($"area of a circle with radius 2.5: {area:F2}");
Console.WriteLine($"2024 is a leap year: {IsLeapYear(2024)}");   // the result is used directly

PrintTitle("Methods");                          // a void method: a statement, not a value
IsLeapYear(1900);                               // the result is computed and discarded

int calls = 0;
int total = Next() + Next() * Next();           // arguments and operands: left to right
Console.WriteLine($"Next() + Next() * Next() = {total}, after {calls} calls");

static double CircleArea(double radius)
{
    double result = Math.PI * radius * radius;
    return result;
}

static bool IsLeapYear(int year)
{
    return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
}

static void PrintTitle(string text)
{
    Console.WriteLine(text.ToUpperInvariant());
    Console.WriteLine(new string('-', text.Length));
}

int Next()
{
    calls++;
    Console.Write($"[call {calls}] ");
    return calls;
}
