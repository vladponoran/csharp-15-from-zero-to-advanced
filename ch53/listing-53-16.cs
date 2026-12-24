// Listing 53.16: a library is the sum of its events
#:project Lectern/src/Lectern.Core
using System.Globalization;
using Lectern;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Ean number = (Ean)Ean.Parse("978-0441013593").Value!;
CopyId copy = new(1);
MemberId ana = new(1);

Event[] events =
[
    new TitleAdded(new Book(number, "Dune", 1965, "Frank Herbert", 412)),
    new CopyAdded(copy, number),
    new MemberJoined(ana, "Ana Radu", MemberKind.Adult, new DateOnly(2028, 3, 1)),
    new CopyLent(copy, ana, new DateOnly(2027, 3, 22)),
    new LoanRenewed(copy, new DateOnly(2027, 4, 5)),
    new CopyReturned(copy),
];

List<Library> versions = [Library.Empty];
foreach (Event happened in events)
{
    versions.Add(versions[^1].Apply(happened));
    string state = versions[^1].Copies.GetValueOrDefault(copy) is Copy known ? known.State.ToString() : "no copy yet";
    Console.WriteLine($"{happened.GetType().Name,-13} {state}");
}

Console.WriteLine($"{versions.Count} versions, and the fifth one still says: {versions[4].Copies[copy].State}");
Console.WriteLine($"the last two share the members: {ReferenceEquals(versions[^1].Members, versions[^2].Members)}");
try
{
    versions[^1].Apply(new CopyLent(copy, new MemberId(7), new DateOnly(2027, 5, 1)));
}
catch (KeyNotFoundException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
