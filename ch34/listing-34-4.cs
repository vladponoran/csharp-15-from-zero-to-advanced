// Listing 34.4: relational patterns on the types that have an order
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Integers: the arms are tested in order, so each one means "from the previous limit up to mine"
foreach (int pages in (int[])[0, 96, 249, 480, 1820])
{
    string size = pages switch
    {
        <= 0 => "invalid",
        < 100 => "a booklet",
        < 300 => "short",
        < 600 => "average",
        _ => "long",
    };
    Console.Write($"{pages}: {size}; ");
}
Console.WriteLine();

// char, decimal, enums and nint have an order too
char key = 'é';
decimal fine = 4.75m;
DayOfWeek day = DayOfWeek.Saturday;
nint offset = -3;
Console.WriteLine($"'é' is a..z: {key is >= 'a' and <= 'z'}, but char.IsLetter: {char.IsLetter(key)}");
Console.WriteLine($"fine is > 2.50m and < 5m: {fine is > 2.50m and < 5m}");
Console.WriteLine($"weekend: {day is >= DayOfWeek.Saturday or DayOfWeek.Sunday}, nint negative: {offset is < 0}");

// NaN is not less than, greater than or equal to anything, so every relational pattern fails
double nan = double.NaN;
Console.WriteLine($"NaN is < 0: {nan is < 0}, is >= 0: {nan is >= 0}, is not < 0: {nan is not < 0}");
double infinity = double.PositiveInfinity;
Console.WriteLine($"infinity is > double.MaxValue: {infinity is > double.MaxValue}");

// A nullable input: null fails every relational pattern, and passes its negation
int? rating = null;
Console.WriteLine($"null is > 3: {rating is > 3}, null is not > 3: {rating is not > 3}, null is <= 3: {rating is <= 3}");

// Against object, a relational pattern also tests the type: the constant 0 is an int
object boxedLong = 5L;
Console.WriteLine($"5L is > 0: {boxedLong is > 0}, is > 0L: {boxedLong is > 0L}");

// The reading of a sensor, classified once and named in each arm
foreach (double celsius in (double[])[-12.5, 0, 21, 38.6, 75, double.NaN])
{
    Console.WriteLine($"{celsius,6}: {Classify(celsius)}");
}

static string Classify(double celsius) => celsius switch
{
    double.NaN => "no reading",
    < -30 or > 60 => "out of range",
    < 0 => "freezing",
    < 25 => "comfortable",
    _ => "hot",
};
