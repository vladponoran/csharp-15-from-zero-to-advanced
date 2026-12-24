// Listing 32.12: Join and the join clause: pairs of items whose keys are equal
Member[] members = [new(1, "Ana"), new(2, "Ion"), new(3, "Maria"), new(4, "Dan"), new(null, "Guest")];
Loan[] loans =
[
    new(2, "Emma"),
    new(1, "Dune"),
    new(9, "Kim"),             // a member that does not exist
    new(2, "Ulysses"),
    new(1, "Persuasion"),
    new(null, "Atlas"),        // a loan without a member number: null never matches, not even null
];

// Method syntax: outer sequence, inner sequence, a key for each, and what to make of each pair
var pairs = members.Join(loans, m => m.Id, l => l.MemberId, (m, l) => $"{m.Name}: {l.Title}");
Console.WriteLine($"Join:        {string.Join(", ", pairs)}");

// Query syntax: join ... in ... on ... equals ...
var query =
    from m in members
    join l in loans on m.Id equals l.MemberId
    select $"{m.Name}: {l.Title}";
Console.WriteLine($"join clause: {string.Join(", ", query)}");

// .NET 11: without a result selector, Join returns tuples of the two items
foreach ((Member member, Loan loan) in members.Join(loans, m => m.Id, l => l.MemberId))
{
    Console.WriteLine($"  tuple: {member} + {loan}");
}

// A key made of two values: anonymous objects on both sides, with the same property names
Copy[] copies = [new("Dune", 1), new("Dune", 2), new("Emma", 1)];
Reservation[] reservations = [new("Dune", 2, "Ana"), new("Emma", 2, "Ion"), new("Emma", 1, "Maria")];
var reserved =
    from c in copies
    join r in reservations on new { c.Title, c.Number } equals new { r.Title, Number = r.CopyNumber }
    select $"{c.Title} #{c.Number} for {r.Reader}";
Console.WriteLine($"composite key: {string.Join(", ", reserved)}");

record Member(int? Id, string Name);
record Loan(int? MemberId, string Title);
record Copy(string Title, int Number);
record Reservation(string Title, int CopyNumber, string Reader);
