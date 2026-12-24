// Listing 43.9: from text to a date
using System.Globalization;

CultureInfo us = CultureInfo.GetCultureInfo("en-US"), gb = CultureInfo.GetCultureInfo("en-GB"), invariant = CultureInfo.InvariantCulture;
Console.WriteLine($"03/04/2027 is {DateOnly.Parse("03/04/2027", us):O} in New York and {DateOnly.Parse("03/04/2027", gb):O} in London");
Console.WriteLine($"13/04/2027 in New York: {DateOnly.TryParse("13/04/2027", us, out _)}");

// Exactly this form, and nothing else
foreach (string text in new[] { "2027-04-03", "2027-4-3", "2027-02-29", " 2027-04-03", "03.04.2027", "20270403" })
{
    bool one = DateOnly.TryParseExact(text, "yyyy-MM-dd", invariant, DateTimeStyles.None, out DateOnly date);
    bool several = DateOnly.TryParseExact(text, ["yyyy-MM-dd", "dd.MM.yyyy", "yyyyMMdd"], invariant, DateTimeStyles.AllowWhiteSpaces, out DateOnly other);
    Console.WriteLine($"{$"'{text}'",-15}one form: {(one ? $"{date:O}" : "no"),-12}three forms: {(several ? $"{other:O}" : "no")}");
}

// Moments
string moment = "2027-01-11T18:05:00Z";
DateTime careless = DateTime.Parse(moment, invariant);
Console.WriteLine($"DateTime.Parse: kind {careless.Kind}");
Console.WriteLine($"RoundtripKind:  {DateTime.Parse(moment, invariant, DateTimeStyles.RoundtripKind):O}");
Console.WriteLine($"DateTimeOffset: {DateTimeOffset.Parse(moment, invariant):O}");
Console.WriteLine($"no offset, taken for UTC: {DateTimeOffset.Parse("2027-01-11 18:05", invariant, DateTimeStyles.AssumeUniversal):O}");
Console.WriteLine($"changed to UTC: {DateTimeOffset.Parse("2027-01-11T18:05:00+02:00", invariant, DateTimeStyles.AdjustToUniversal):O}");
Console.WriteLine($"two digits for the year: {DateOnly.ParseExact("49", "yy", invariant).Year} and {DateOnly.ParseExact("50", "yy", invariant).Year}");
Console.WriteLine($"only a time: {TimeOnly.Parse("6:05 PM", us):O}, {TimeOnly.TryParseExact("18:05", "HH:mm", invariant, DateTimeStyles.None, out _)}");
