// Listing 5.18: number styles and cultures in parsing
using System.Globalization;

CultureInfo invariant = CultureInfo.InvariantCulture;
CultureInfo romanian = new("ro-RO");

Console.WriteLine($"\"+5\" -> {int.Parse("+5")}, \" -12 \" -> {int.Parse(" -12 ")}");

bool okThousands = int.TryParse("1,000", out int plain);
Console.WriteLine($"\"1,000\" with default style: {okThousands}");
int withThousands = int.Parse("1,000", NumberStyles.AllowThousands, invariant);
Console.WriteLine($"\"1,000\" with AllowThousands: {withThousands}");

int fromHex = int.Parse("FF", NumberStyles.HexNumber);
Console.WriteLine($"\"FF\" as hex: {fromHex}");

double usStyle = double.Parse("1234.5", invariant);
double roStyle = double.Parse("1234,5", romanian);
Console.WriteLine($"invariant \"1234.5\" = {usStyle.ToString(invariant)}, ro-RO \"1234,5\" = {roStyle.ToString(invariant)}");

bool parsed = double.TryParse("3,5", NumberStyles.Float, invariant, out double wrong);
Console.WriteLine($"\"3,5\" in the invariant culture: {parsed}");

try
{
    Convert.ToInt32("");
}
catch (FormatException e)
{
    Console.WriteLine($"Convert.ToInt32(\"\"): {e.GetType().Name}");
}
Console.WriteLine($"Convert.ToInt32(null as string) = {Convert.ToInt32((string?)null)}");
