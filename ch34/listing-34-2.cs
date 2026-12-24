// Listing 34.2: constant patterns: which constants, and how they are compared
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Literals, named constants, enum members and null: anything the compiler knows
const int Shelves = 12;
foreach (object? value in (object?[])[12, "stop", 'q', DayOfWeek.Sunday, null, true, 12.0])
{
    string meaning = value switch
    {
        Shelves => "the number of shelves",
        "stop" => "the command stop",
        'q' => "the key q",
        DayOfWeek.Sunday => "the day the library is closed",
        null => "nothing",
        true => "yes",
        _ => $"no constant matched ({value.GetType().Name})",
    };
    Console.WriteLine($"{value ?? "null",-6} {meaning}");
}

// Against object, the type of the constant must match exactly: 1 is an int, 1L a long, 1.0 a double
object[] ones = [1, 1L, 1.0, 1m, (byte)1];
foreach (object one in ones)
{
    Console.WriteLine($"{one.GetType().Name,-7} is 1: {one is 1,-5} is 1L: {one is 1L,-5} is 1.0: {one is 1.0,-5} is 1m: {one is 1m}");
}

// Against a typed value, the constant is converted to that type first
long big = 1;
byte small = 1;
Console.WriteLine($"long is 1: {big is 1}, byte is 1: {small is 1}");

// Floating point: NaN matches NaN, and -0.0 matches 0.0, as double.Equals says
double nan = double.NaN, negativeZero = -0.0;
Console.WriteLine($"NaN is double.NaN: {nan is double.NaN}, NaN == NaN: {nan == double.NaN}");
Console.WriteLine($"-0.0 is 0.0: {negativeZero is 0.0}, -0.0 == 0.0: {negativeZero == 0.0}");

// Strings compare ordinally: case matters, and the culture plays no part
string command = "Stop";
Console.WriteLine($"\"Stop\" is \"stop\": {command is "stop"}, ignoring case: {command.Equals("stop", StringComparison.OrdinalIgnoreCase)}");

// A constant pattern never calls a user-defined ==
var odd = new Odd();
Console.WriteLine($"odd == null: {odd == null}, odd is null: {odd is null}");

sealed class Odd
{
    public static bool operator ==(Odd? left, Odd? right) => true;     // a broken operator, on purpose
    public static bool operator !=(Odd? left, Odd? right) => false;
    public override bool Equals(object? obj) => ReferenceEquals(this, obj);
    public override int GetHashCode() => 0;
}
