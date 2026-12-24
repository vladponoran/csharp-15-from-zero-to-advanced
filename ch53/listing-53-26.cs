// Listing 53.26: questions about today and about the past
#:project Lectern/src/Lectern.Core
using System.Globalization;
using Lectern;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var clock = new MovingClock();
var desk = (Desk)Desk.Open(new NoFile(), new Rulebook(new Policy()), clock).Value!;
Ean dune = Number("9780441013593"), emma = Number("9780141439587"), kim = Number("9780141183633"), moby = Number("9780142437247");
foreach (Command command in (Command[])
[
    new AddTitle(new Book(dune, "Dune", 1965, "Frank Herbert", 412)), new AddTitle(new Book(emma, "Emma", 1815, "Jane Austen", 474)),
    new AddTitle(new AudioBook(Number("2000000000039"), "Emma", 1815, "Jane Austen", "Cătălina Ene", 960)),
    new AddTitle(new Book(kim, "Kim", 1901, "Rudyard Kipling", 368)), new AddTitle(new Book(moby, "Moby-Dick", 1851, "Herman Melville", 720)),
    new AddCopy(dune), new AddCopy(dune), new AddCopy(emma), new AddCopy(Number("2000000000039")), new AddCopy(kim), new AddCopy(moby),
    new Join("Ana Radu", MemberKind.Adult), new Join("Ion Pop", MemberKind.Adult),
])
{
    desk.Handle(command);
}
Lend(1, 1); Lend(5, 1);
clock.Days += 5;
Lend(2, 2); Lend(3, 2); Lend(6, 2);
clock.Days += 20;
desk.Handle(new Return(new CopyId(1)));
Lend(1, 2);
desk.Handle(new Reserve(kim, new MemberId(2)));

foreach (string text in (string[])["emma", "HER", "catalina", "austen emma", "dracula"])
{
    Console.WriteLine($"{text}: {string.Join(" | ", desk.Library.Find(text).Select(hit => $"{hit.Title.Name} {hit.OnShelf}/{hit.Copies}"))}");
}
Hit first = desk.Library.Find("dune").First();
Console.WriteLine($"Dune comes back on {first.NextBack:MMM d}");
Console.WriteLine($"on the shelf now: {string.Join(", ", desk.Library.Find("").Where(hit => hit.OnShelf > 0).Select(hit => hit.Title.Name))}");

Console.WriteLine($"\nlate on {desk.Today:MMM d}:");
foreach (LateLoan late in desk.Library.LateLoans(desk.Today))
{
    Console.WriteLine($"  {late.Days} days: {late.Title.Name}, {late.Member.Name}");
}
Account ion = desk.Library.AccountOf(new MemberId(2))!;
Console.WriteLine($"{ion.Member.Name} has {string.Join(", ", ion.Loans.Select(loan => loan.Title.Name))}, waits for {ion.Waiting[0].Title.Name}, place {ion.Waiting[0].Place}");

Console.WriteLine($"\nmost popular: {string.Join(", ", desk.History.MostPopular(desk.Library).Take(3).Select(pair => $"{pair.Title.Name} ({pair.Loans})"))}");
var never = desk.Library.Titles.Values.ExceptBy(desk.History.MostPopular(desk.Library).Select(pair => pair.Title.Ean), title => title.Ean);
Console.WriteLine($"never borrowed: {string.Join(", ", never.Select(title => $"{title.Name} ({title.GetType().Name})"))}");

void Lend(int copy, int member) => desk.Handle(new Lend(new CopyId(copy), new MemberId(member)));

static Ean Number(string digits) => (Ean)Ean.Parse(digits).Value!;

internal sealed class NoFile : IEventStore
{
    private readonly List<Entry> entries = [];
    public IReadOnlyList<Entry> Entries => entries;
    public void Append(Entry entry) => entries.Add(entry);
}

internal sealed class MovingClock : TimeProvider
{
    public int Days { get; set; }
    public override DateTimeOffset GetUtcNow() => new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero).AddDays(Days);
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
