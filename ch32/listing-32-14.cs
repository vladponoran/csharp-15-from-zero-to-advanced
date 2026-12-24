// Listing 32.14: GroupJoin, and the outer joins LeftJoin, RightJoin and FullJoin
Member[] members = [new(1, "Ana"), new(2, "Ion"), new(3, "Maria")];
Loan[] loans = [new(2, "Emma"), new(1, "Dune"), new(9, "Kim"), new(2, "Ulysses")];

// GroupJoin: every outer item with the (possibly empty) group of its inner items
var cards = members.GroupJoin(loans, m => m.Id, l => l.MemberId,
    (m, ls) => $"{m.Name} [{string.Join(", ", ls.Select(l => l.Title))}]");
Console.WriteLine($"GroupJoin:      {string.Join("  ", cards)}");

// Query syntax: join ... into gives the group a name
var counted =
    from m in members
    join l in loans on m.Id equals l.MemberId into theirs
    select $"{m.Name} {theirs.Count()}";
Console.WriteLine($"join ... into:  {string.Join(", ", counted)}");

// The classic left join: join ... into, then a second from over the group, with DefaultIfEmpty
var classic =
    from m in members
    join l in loans on m.Id equals l.MemberId into theirs
    from l in theirs.DefaultIfEmpty()
    select $"{m.Name}: {l?.Title ?? "-"}";
Console.WriteLine($"classic left:   {string.Join(", ", classic)}");

// LeftJoin (.NET 10): the same result in one operator; the inner item may be null
var left = members.LeftJoin(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m.Name}: {l?.Title ?? "-"}");
Console.WriteLine($"LeftJoin:       {string.Join(", ", left)}");

// RightJoin keeps every inner item; FullJoin (.NET 11) keeps every item of both sides
var right = members.RightJoin(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m?.Name ?? "?"}: {l.Title}");
Console.WriteLine($"RightJoin:      {string.Join(", ", right)}");
var full = members.FullJoin(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m?.Name ?? "?"}: {l?.Title ?? "-"}");
Console.WriteLine($"FullJoin:       {string.Join(", ", full)}");

// Without a result selector, the outer joins return tuples, with null for the missing side...
List<string> shown = [];
foreach (var (member, loan) in members.FullJoin(loans, m => m.Id, l => l.MemberId))
{
    shown.Add($"({member?.Name ?? "null"}, {loan?.Title ?? "null"})");
}
Console.WriteLine($"tuples: {string.Join(" ", shown)}");
// ...but a missing value type is default, 0 here, which looks like a real value
int[] ids = [1, 2, 3];
int[] loanIds = [2, 9];
Console.WriteLine($"ints: {string.Join(" ", ids.FullJoin(loanIds, i => i, j => j))}");

record Member(int Id, string Name);
record Loan(int MemberId, string Title);
