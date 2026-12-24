// Listing 6.8: the same values in four cultures
using System.Globalization;

double amount = 1234567.891;
DateTime date = new(2026, 11, 10, 14, 30, 0);

string[] names = ["en-US", "en-GB", "ro-RO", "de-DE"];
foreach (string name in names)
{
    CultureInfo culture = CultureInfo.GetCultureInfo(name);
    string number = amount.ToString("N2", culture);
    string currency = amount.ToString("C", culture);
    string shortDate = date.ToString("d", culture);
    string longDate = date.ToString("D", culture);
    Console.WriteLine($"{name}: {number} | {currency} | {shortDate} | {longDate}");
}

CultureInfo invariant = CultureInfo.InvariantCulture;
Console.WriteLine($"Invariant: {amount.ToString("N2", invariant)} | {date.ToString("d", invariant)} | {date.ToString("yyyy-MM-dd HH:mm", invariant)}");

Console.WriteLine(string.Create(CultureInfo.GetCultureInfo("ro-RO"), $"Interpolated in ro-RO: {amount:N2}"));
Console.WriteLine(FormattableString.Invariant($"Interpolated, invariant: {amount:N2}"));
