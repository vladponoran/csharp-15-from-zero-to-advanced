// Listing 21.3: equality of floating-point and decimal numbers
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double nan = double.NaN;
double alsoNan = 0.0 / 0.0;
Console.WriteLine($"NaN == NaN: {nan == alsoNan}, NaN.Equals(NaN): {nan.Equals(alsoNan)}, NaN != NaN: {nan != alsoNan}");
Console.WriteLine($"double.IsNaN: {double.IsNaN(alsoNan)}, NaN < 1: {nan < 1}, NaN >= 1: {nan >= 1}");
Console.WriteLine($"0.0 == -0.0: {0.0 == -0.0}, Equals: {0.0.Equals(-0.0)}, same hash: {0.0.GetHashCode() == (-0.0).GetHashCode()}");
Console.WriteLine($"but 1 / 0.0 = {1 / 0.0}, 1 / -0.0 = {1 / -0.0}");

double sum = 0.1 + 0.2;
Console.WriteLine($"0.1 + 0.2 == 0.3: {sum == 0.3}, sum = {sum:R}");
Console.WriteLine($"absolute tolerance 1e-9: {Math.Abs(sum - 0.3) <= 1e-9}");
Console.WriteLine($"relative tolerance:      {NearlyEqual(sum, 0.3)}");
double big = 1e20;
double next = Math.BitIncrement(big);     // the next double after 1e20
Console.WriteLine($"1e20 and the next double differ by {next - big}");
Console.WriteLine($"  absolute tolerance: {Math.Abs(next - big) <= 1e-9}, relative: {NearlyEqual(next, big)}");

float f = 0.1f;
Console.WriteLine($"0.1f == 0.1: {f == 0.1}, (double)0.1f = {(double)f:R}");
Console.WriteLine($"0.1f == (float)0.1: {f == (float)0.1}");

decimal d = 0.1m + 0.2m;
Console.WriteLine($"0.1m + 0.2m == 0.3m: {d == 0.3m}");
Console.WriteLine($"1.0m == 1.00m: {1.0m == 1.00m}, but printed {1.0m} and {1.00m}");
Console.WriteLine($"1m / 3 * 3 == 1m: {1m / 3 * 3 == 1m}, value {1m / 3 * 3}");

static bool NearlyEqual(double a, double b)
{
    double scale = Math.Max(Math.Abs(a), Math.Abs(b));
    return Math.Abs(a - b) <= scale * 1e-12;
}
