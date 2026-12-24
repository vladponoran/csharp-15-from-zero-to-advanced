// Listing 34.8: extended property patterns, null along the path, and how often a property is read
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Loan?[] loans =
[
    new(new Reader("Ana", new Address("Cluj", "400001")), "Emma"),
    new(new Reader("Ion", new Address("Iasi", "700001")), "Dune"),
    new(new Reader("Dan", null), "Persuasion"),
    new(null, "Lost Book"),
    null,
];

// Reader.Home.City: a path of properties, written once; a null anywhere on the path means "no match"
foreach (Loan? loan in loans)
{
    bool extended = loan is { Reader.Home.City: "Cluj" };
    bool nested = loan is { Reader: { Home: { City: "Cluj" } } };          // the same pattern, spelled out
    bool operators = loan?.Reader?.Home?.City == "Cluj";                     // the same test with ?. and ==
    string where = loan switch
    {
        { Reader.Home.City: var city, Reader.Name: var name } => $"{name} lives in {city}",
        { Reader.Name: var name } => $"{name} has no address",
        { Title: var title } => $"\"{title}\" has no reader",
        null => "no loan at all",
    };
    Console.WriteLine($"{extended,-5} {nested,-5} {operators,-5} {where}");
}

// A path can end in any pattern, and it can go through extension properties too
var cluj = loans[0]!;
Console.WriteLine($"postcode of six digits: {cluj is { Reader.Home.Postcode.Length: 6 }}, " +
                  $"in the north-west: {cluj is { Reader.Home.IsNorthWest: true }}");

// Each property is read at most once per test, however many arms mention it
var counted = new Counted(pages: 412, year: 1965);
string verdict = counted switch
{
    { Pages: > 1000 } => "long",
    { Pages: > 300, Year: < 1900 } => "long classic",
    { Pages: > 300, Year: >= 1900 } => "long and modern",
    _ => "other",
};
Console.WriteLine($"{verdict}: Pages read {counted.PagesReads} time(s), Year read {counted.YearReads} time(s)");

record Address(string City, string Postcode);
record Reader(string Name, Address? Home);
record Loan(Reader? Reader, string Title);

static class AddressExtensions
{
    extension(Address address)
    {
        public bool IsNorthWest => address.Postcode[0] is '3' or '4';
    }
}

sealed class Counted(int pages, int year)
{
    public int PagesReads { get; private set; }
    public int YearReads { get; private set; }
    public int Pages { get { PagesReads++; return pages; } }
    public int Year { get { YearReads++; return year; } }
}
