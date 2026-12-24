// Listing 21.26: how user-defined conversions combine with built-in ones
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Percent half = (Percent)50;                // int -> double (built-in), then double -> Percent
int rounded = (int)(Percent)33.7;          // Percent -> double, then double -> int (built-in, explicit)
Console.WriteLine($"half = {half}, rounded = {rounded}");

Percent? maybe = (Percent?)(double?)null;  // a lifted conversion: null stays null
double? maybeValue = maybe;
Console.WriteLine($"lifted: {(maybeValue is null ? "null" : maybeValue.ToString())}");

object boxed = 50.0;
try
{
    Percent fromObject = (Percent)boxed;   // an unboxing, not the user-defined conversion
}
catch (InvalidCastException)
{
    Console.WriteLine("(Percent)boxed: InvalidCastException");
}
Console.WriteLine($"(Percent)(double)boxed: {(Percent)(double)boxed}");

object p = half;
Console.WriteLine($"p is double: {p is double}, p is Percent: {p is Percent}");

Grade g = (Grade)(Percent)92.0;            // two user-defined conversions need two casts
Console.WriteLine($"grade: {g}");

try
{
    byte small = checked((byte)(Score)300);
}
catch (OverflowException)
{
    Console.WriteLine("checked((byte)score): OverflowException");
}
Console.WriteLine($"unchecked((byte)score): {unchecked((byte)(Score)300)}");

readonly struct Percent
{
    private Percent(double value) => Value = value;
    public double Value { get; }
    public static explicit operator Percent(double value) =>
        value >= 0 && value <= 100 ? new Percent(value) : throw new ArgumentOutOfRangeException(nameof(value));
    public static implicit operator double(Percent p) => p.Value;
    public override string ToString() => $"{Value}%";
}

readonly struct Grade(char letter)
{
    public char Letter { get; } = letter;
    public static explicit operator Grade(Percent p) => new Grade(p.Value >= 90 ? 'A' : p.Value >= 75 ? 'B' : 'C');
    public override string ToString() => Letter.ToString();
}

readonly struct Score(int points)
{
    public int Points { get; } = points;
    public static explicit operator Score(int points) => new Score(points);
    public static explicit operator byte(Score s) => unchecked((byte)s.Points);
    public static explicit operator checked byte(Score s) => checked((byte)s.Points);
}
