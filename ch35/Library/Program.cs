using System.Globalization;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// 1. The books, added quietly this time
var books = new KeyedStore<string, Book>();
Book[] arrivals =
[
    new("978-0441013593", "Dune", "Herbert", 1965, 412),
    new("978-0141439587", "Emma", "Austen", 1815, 474),
    new("978-0061054884", "The Dispossessed", "Le Guin", 1974, 387),
    new("978-0140449136", "Persuasion", "Austen", 1817, 249),
    new("978-0198611868", "Oxford Dictionary", "Oxford", 1989, 1820),
    new("978-0099448822", "The Remains of the Day", "Ishiguro", 1989, 245),
];
foreach (Book book in arrivals)
{
    books.Add(book);
}

// 2. The shelves: Publication is closed now, and Rules.Shelf has no discard
Publication[] collection = [.. books, new Magazine("0028-0836", 1, "Nature", 1869, 30)];
foreach (var shelf in collection.GroupBy(Rules.Shelf))
{
    Console.WriteLine($"{shelf.Key,-17} {string.Join(", ", shelf.Select(p => p.Title))}");
}

// 3. The desk, driven by lines of text
var desk = new LendingDesk(books, ["978-0198611868"], Fines.PerDay(0.25m).AfterGrace(3).CappedAt(10m));
desk.Activity += (_, e) => Console.WriteLine($"    {Notices.Describe(e)}");
var members = new MemberList { new(7, "Ana"), new(8, "Ion"), new(9, "Maria"), new(10, "Dan") };
var console = new DeskConsole(desk, members, new DateOnly(2027, 1, 4));
string[] script =
[
    "lend 978-0441013593 to 7",
    "lend 978-0441013593 to 8",
    "lend 978-0441013593 to 10",
    "waiting 978-0441013593",
    "lend 978-0140449136 to 9",
    "lend 978-0141439587 to 12",
    "lend dune",
    "lend 978-0141439587 to ana",
    "borrow 978-0141439587",
    "",
    "date 2027-02-01",
    "overdue",
    "return 978-0441013593",
    "waiting 978-0441013593",
    "return 978-0140449136",
    "history 4",
];
foreach (string line in script)
{
    Console.WriteLine($"> {line}");
    Console.WriteLine($"  {console.Run(line)}");
}
