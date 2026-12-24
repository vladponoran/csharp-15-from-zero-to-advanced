// Listing 24.13: generic records and record structs
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var years = new Pair<int>(1965, 1969);
var titles = new Pair<string>("Dune", "Emma");
var copy = titles with { Second = "Walden" };

Console.WriteLine(years);
Console.WriteLine($"{titles} -> {copy}");
Console.WriteLine($"equal: {years == new Pair<int>(1965, 1969)}");

var (first, second) = titles;                      // deconstruction, as in section 20.3
Console.WriteLine($"first {first}, second {second}");

var loanPeriod = new Interval<DateOnly>(new DateOnly(2027, 1, 6), new DateOnly(2027, 1, 27));
var shelfRange = new Interval<int>(100, 199);
Console.WriteLine(loanPeriod);
Console.WriteLine($"{shelfRange.From} to {shelfRange.To}, {shelfRange.GetType().Name}");

record Pair<T>(T First, T Second);

readonly record struct Interval<T>(T From, T To);
