// Listing 32.15: a cross join with two from clauses, and why join is faster than from ... where
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string[] rooms = ["Reading room", "Basement"];
string[] days = ["Mon", "Wed", "Fri"];

// Two independent from clauses: every room with every day, a cross join (Cartesian product)
var slots =
    from r in rooms
    from d in days
    select $"{r} {d}";
Console.WriteLine($"{slots.Count()} slots: {string.Join(", ", slots)}");
// The same in method syntax: SelectMany with a result selector
var same = rooms.SelectMany(r => days, (r, d) => $"{r} {d}");
Console.WriteLine($"SelectMany gives the same: {slots.SequenceEqual(same)}");

// A join written as a cross join filtered by where gives the same pairs...
List<Member> members = [.. Enumerable.Range(1, 200).Select(i => new Member(i, $"M{i}"))];
List<Loan> loans = [.. Enumerable.Range(1, 1000).Select(i => new Loan(i % 250 + 1, $"Book {i}"))];
int keyCalls = 0;
int Key(int id)
{
    keyCalls++;
    return id;
}
var filtered =
    from m in members
    from l in loans
    where Key(m.Id) == Key(l.MemberId)
    select (m.Name, l.Title);
int pairs = filtered.Count();
Console.WriteLine($"from ... where: {pairs} pairs, {keyCalls:N0} key computations");

// ...but join computes each key once and finds the matches in a hash table
keyCalls = 0;
var joined =
    from m in members
    join l in loans on Key(m.Id) equals Key(l.MemberId)
    select (m.Name, l.Title);
pairs = joined.Count();
Console.WriteLine($"join:           {pairs} pairs, {keyCalls:N0} key computations");
Console.WriteLine($"same pairs, same order: {filtered.SequenceEqual(joined)}");

record Member(int Id, string Name);
record Loan(int MemberId, string Title);
