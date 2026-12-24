// Listing 53.27: a mistake is corrected, and nothing is erased
#:project Lectern/src/Lectern.Core
#:project Lectern/src/Lectern.Storage
using System.Globalization;
using Lectern;
using Lectern.Storage;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const string folder = "listing-53-27-files";                                   // created here, and deleted at the end
Directory.CreateDirectory(folder);
string path = Path.Combine(folder, "events.jsonl");
var clock = new MovingClock();
var rules = new Rulebook(new Policy());
Ean dune = (Ean)Ean.Parse("9780441013593").Value!, emma = (Ean)Ean.Parse("9780141439587").Value!;
CopyId copyOfDune = new(1), copyOfEmma = new(2);
MemberId ana = new(1), ion = new(2);

using (EventFile file = (EventFile)EventFile.Open(path).Value!)
{
    var desk = (Desk)Desk.Open(file, rules, clock).Value!;
    foreach (Command command in (Command[])
    [
        new AddTitle(new Book(dune, "Dune", 1965, "Frank Herbert", 412)), new AddTitle(new Book(emma, "Emma", 1815, "Jane Austen", 474)),
        new AddCopy(dune), new AddCopy(emma), new Join("Ana Radu", MemberKind.Adult), new Join("Ion Pop", MemberKind.Adult),
        new Lend(copyOfDune, ion),                                             // but it was Ana who took it home
        new Lend(copyOfEmma, ana),
    ])
    {
        desk.Handle(command);
    }

    clock.Days = 24;
    Console.WriteLine($"late on {desk.Today:MMM d}: {string.Join(", ", desk.Library.LateLoans(desk.Today).Select(late => $"{late.Title.Name} ({late.Member.Name})"))}");
    Show("Return, only as a question", rules.Decide(desk.Library, new Return(copyOfDune), desk.Today));

    Do(desk, new UndoLoan(copyOfDune, ""));
    Do(desk, new UndoLoan(copyOfDune, "it was the card of Ana"));
    Do(desk, new Lend(copyOfDune, ana));

    Do(desk, new Return(copyOfEmma));
    Do(desk, new Waive(ana, new Money(1.00m), "closed on Monday"));
    Do(desk, new Waive(ana, new Money(0.20m), "closed on Monday"));

    Console.WriteLine($"\nIon owes {desk.Library.Members[ion].Owes}, Ana owes {desk.Library.Members[ana].Owes}");
    Console.WriteLine($"popular: {string.Join(", ", desk.History.MostPopular(desk.Library).Select(pair => $"{pair.Title.Name} ({pair.Loans})"))}");
}
Console.WriteLine("\nin the file:");
foreach (string line in File.ReadLines(path).Where(line => line.Contains("\"copy\":1,\"member\"") || line.Contains("fee")))
{
    Console.WriteLine(line);
}
Directory.Delete(folder, recursive: true);

static void Do(Desk desk, Command command) => Show(command.GetType().Name, desk.Handle(command));

static void Show(string what, Decision decision) => Console.WriteLine($"{what}: " + decision switch
{
    Accepted(var events) => string.Join(", ", events),
    Refusal refusal => $"no, {refusal}",
});

internal sealed class MovingClock : TimeProvider
{
    public int Days { get; set; }
    public override DateTimeOffset GetUtcNow() => new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero).AddDays(Days);
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
