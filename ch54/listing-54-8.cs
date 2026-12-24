// Listing 54.8: two callers at the same time, and one copy
#:project Lectern/src/Lectern.Core
using System.Globalization;
using Lectern;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
using var together = new Barrier(2);
var store = new SlowStore();
var desk = (Desk)Desk.Open(store, new Rulebook(new Policy()), TimeProvider.System).Value!;
Ean dune = (Ean)Ean.Parse("9780441013593").Value!;
foreach (Command command in (Command[])[new AddTitle(new Book(dune, "Dune", 1965, "Frank Herbert", 412)), new AddCopy(dune),
    new Join("Ana Radu", MemberKind.Adult), new Join("Ion Pop", MemberKind.Adult)])
{
    desk.Handle(command);
}

store.BeforeWriting = () => together.SignalAndWait(TimeSpan.FromSeconds(5));   // the unlucky moment: both have decided, and nobody has written
Decision[] answers = await Task.WhenAll(
    Task.Run(() => desk.Handle(new Lend(new CopyId(1), new MemberId(1)))),
    Task.Run(() => desk.Handle(new Lend(new CopyId(1), new MemberId(2)))));

foreach (Decision answer in answers)
{
    Console.WriteLine(answer is Accepted(var events) ? $"accepted: {events[0]}" : $"refused: {answer.Value}");
}
Console.WriteLine($"loans of the copy #1 in the history: {desk.History.SelectMany(entry => entry.Events).OfType<CopyLent>().Count()}");
Console.WriteLine($"readers who have it now: {desk.Library.Copies.Values.Count(copy => copy.State is OnLoan)}");
Console.WriteLine($"the next start: {(Desk.Open(store, new Rulebook(new Policy()), TimeProvider.System) is Problem(var message) ? message : "no problem")}");

internal sealed class SlowStore : IEventStore
{
    private readonly List<Entry> entries = [];

    public Action BeforeWriting { get; set; } = () => { };
    public IReadOnlyList<Entry> Entries => entries;

    public void Append(Entry entry)
    {
        BeforeWriting();
        lock (entries)
        {
            entries.Add(entry);
        }
    }
}
