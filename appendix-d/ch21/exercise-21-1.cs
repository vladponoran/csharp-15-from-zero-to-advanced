// Exercise 21.1: a Fraction struct with full equality, order and arithmetic
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Fraction half = new Fraction(1, 2);
Fraction third = new Fraction(1, 3);
Console.WriteLine($"{half} + {third} = {half + third}");
Console.WriteLine($"{half} - {third} = {half - third}");
Console.WriteLine($"{half} * {third} = {half * third}");
Console.WriteLine($"{half} / {third} = {half / third}");
Console.WriteLine($"-{half} = {-half}, 6/-8 = {new Fraction(6, -8)}");
Console.WriteLine($"2/4 == 1/2: {new Fraction(2, 4) == half}, same hash: {new Fraction(2, 4).GetHashCode() == half.GetHashCode()}");
Console.WriteLine($"1/3 < 1/2: {third < half}, 3 > 5/2: {3 > new Fraction(5, 2)}");
Console.WriteLine($"(double)(2/3) = {(double)new Fraction(2, 3):0.0000}");

Fraction[] values = [new Fraction(3, 4), 1, new Fraction(-1, 2), new Fraction(2, 3), Fraction.Zero];
Array.Sort(values);
Console.WriteLine($"sorted: {string.Join("  ", values)}");

try
{
    Fraction bad = half / Fraction.Zero;
}
catch (DivideByZeroException e)
{
    Console.WriteLine($"half / 0: {e.Message}");
}

readonly struct Fraction : IEquatable<Fraction>, IComparable<Fraction>
{
    public static readonly Fraction Zero = new Fraction(0, 1);

    private readonly long denominatorMinusOne;   // so that default(Fraction) is 0/1

    public Fraction(long numerator, long denominator)
    {
        if (denominator == 0) throw new DivideByZeroException("The denominator is zero.");
        if (denominator < 0) { numerator = -numerator; denominator = -denominator; }
        long gcd = Gcd(Math.Abs(numerator), denominator);
        Numerator = numerator / gcd;
        denominatorMinusOne = denominator / gcd - 1;
    }

    public long Numerator { get; }
    public long Denominator => denominatorMinusOne + 1;

    private static long Gcd(long a, long b)
    {
        while (b != 0) (a, b) = (b, a % b);
        return a == 0 ? 1 : a;
    }

    public static implicit operator Fraction(int value) => new Fraction(value, 1);
    public static explicit operator double(Fraction f) => (double)f.Numerator / f.Denominator;

    public static Fraction operator +(Fraction a, Fraction b) =>
        new Fraction(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
    public static Fraction operator -(Fraction a, Fraction b) => a + -b;
    public static Fraction operator -(Fraction a) => new Fraction(-a.Numerator, a.Denominator);
    public static Fraction operator *(Fraction a, Fraction b) =>
        new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
    public static Fraction operator /(Fraction a, Fraction b) =>
        new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);

    public bool Equals(Fraction other) => Numerator == other.Numerator && Denominator == other.Denominator;
    public override bool Equals(object? obj) => obj is Fraction other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);
    public int CompareTo(Fraction other) =>
        (Numerator * other.Denominator).CompareTo(other.Numerator * Denominator);

    public static bool operator ==(Fraction a, Fraction b) => a.Equals(b);
    public static bool operator !=(Fraction a, Fraction b) => !a.Equals(b);
    public static bool operator <(Fraction a, Fraction b) => a.CompareTo(b) < 0;
    public static bool operator >(Fraction a, Fraction b) => a.CompareTo(b) > 0;
    public static bool operator <=(Fraction a, Fraction b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Fraction a, Fraction b) => a.CompareTo(b) >= 0;

    public override string ToString() => Denominator == 1 ? $"{Numerator}" : $"{Numerator}/{Denominator}";
}
