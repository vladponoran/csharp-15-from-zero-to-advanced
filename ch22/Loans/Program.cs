// Program.cs: the top-level statements
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Member ana = new Member(1, "Ana", MaxLoans: 2);
Member dan = new Member(2, "Dan", MaxLoans: 1) { Blocked = true };
Member eva = new Member(3, "Eva", MaxLoans: 3);
Book dune = new Book("978-0441013593", "Dune");
Book emma = new Book("978-0141439587", "Emma");
Book walden = new Book("978-0691096124", "Walden");

Library library = new Library([ana, dan, eva], [dune, emma, walden]);
DateOnly today = new DateOnly(2026, 12, 16);

string[] script =
[
    "borrow 1 978-0441013593",
    "borrow 3 978-0441013593",
    "borrow 2 978-0141439587",
    "borrow 9 978-0141439587",
    "borrow 1 978-0000000000",
    "borrow 1 978-0141439587",
    "borrow 1 978-0691096124",
    "lend 1 978-0691096124",
    "borrow one 978-0691096124",
    "wait 10",
    "return 978-0141439587",
    "return 978-0141439587",
    "wait 20",
    "return 978-0441013593",
    "borrow 3 978-0441013593",
];

int succeeded = 0, refused = 0, badLines = 0;
foreach (string line in script)
{
    DateOnly date = today;                    // the date before the line runs
    Request request = Request.Parse(line);
    string outcome = request switch
    {
        CheckoutRequest c => Count(library.Checkout(c.MemberId, c.Isbn, today)),
        ReturnRequest r => Count(library.Return(r.Isbn, today)),
        AdvanceDays a => Advance(a.Days),
        BadLine bad => Bad(bad),
    };
    Console.WriteLine($"{date:MM-dd} {line,-26} {outcome}");
}
Console.WriteLine($"succeeded: {succeeded}, refused: {refused}, bad lines: {badLines}");
Console.WriteLine($"loans now: Ana {library.CountLoans(ana)}, Eva {library.CountLoans(eva)}");

string Count(IResult result)
{
    if (result.Succeeded) succeeded++; else refused++;
    return result.Describe();
}

string Bad(BadLine bad)
{
    badLines++;
    return $"??    {bad.Problem}";
}

string Advance(int days)
{
    today = today.AddDays(days);
    return $"..    {days} days later";
}
