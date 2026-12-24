// Listing 12.9: the exceptions that the runtime and the base library throw most often
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int zero = 0;
int big = int.MaxValue;
string? missing = null;
int[] small = [1, 2, 3];
object boxed = "text";
int? noValue = null;
string[] labels =
[
    "10 / zero", "10.0 / zero", "10m / zero", "checked(big + 1)", "int.Parse(\"12a\")", "small[3]",
    "missing.Length", "(int)boxed", "\"abc\".Substring(5)", "noValue.Value", "string.Format(\"{1}\", 5)",
];

for (int test = 0; test < labels.Length; test++)
{
    try
    {
        object result = test switch
        {
            0 => 10 / zero,
            1 => 10.0 / zero,                       // floating point: no exception (Chapter 5)
            2 => 10m / zero,
            3 => checked(big + 1),
            4 => int.Parse("12a"),
            5 => small[3],
            6 => missing!.Length,
            7 => (int)boxed,
            8 => "abc".Substring(5),
            9 => noValue!.Value,
            _ => string.Format("{1}", 5),
        };
        Console.WriteLine($"{labels[test],-24} no exception: {result}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{labels[test],-24} {e.GetType().Name,-28} {e.Message}");
    }
}
