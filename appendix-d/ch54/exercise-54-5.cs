// Exercise 54.5: what may leave the desk?
#:project ../../ch54/Lectern/src/Lectern.Core
#:project ../../ch54/Lectern/src/Lectern.Services
using Lectern;
using Lectern.Services;

var desk = (Desk)Desk.Open(new ListStore(), new Rulebook(new Policy()), TimeProvider.System).Value!;
await using var front = new FrontDesk(desk);
await JoinAsync("Ana Radu");
await JoinAsync("Ion Pop");

await TryAsync("a) the library", desk => desk.Library.Members.Values.Select(member => member.Name));
await TryAsync("b) the history itself", desk => desk.History.SelectMany(entry => entry.Events).OfType<MemberJoined>().Select(joined => joined.Name));
await TryAsync("c) a copy of the history", desk => desk.History.SelectMany(entry => entry.Events).OfType<MemberJoined>().Select(joined => joined.Name).ToArray());

int late = 0;
IEnumerable<string> names = await front.AskAsync(desk => desk.Library.Members.Values.Select(member => { late = desk.Library.Members.Count; return member.Name; }));
await JoinAsync("Eva Marin");
Console.WriteLine($"d) a function that asks the desk once more: {names.Count()} names from one library, {late} members in the other");

// Begins to read, then somebody else changes the library, and then reads on.
async Task TryAsync(string what, Func<Desk, IEnumerable<string>> question)
{
    IEnumerable<string> answer = await front.AskAsync(question);
    using IEnumerator<string> reader = answer.GetEnumerator();
    int count = 0;
    try
    {
        while (reader.MoveNext())
        {
            if (++count == 1)
            {
                await JoinAsync("Mia Marin");
            }
        }
        Console.WriteLine($"{what}: {count} names");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"{what}: {e.Message}");
    }
}

Task JoinAsync(string name) => front.AskAsync(desk => desk.Handle(new Join(name, MemberKind.Adult)));

internal sealed class ListStore : IEventStore
{
    private readonly List<Entry> entries = [];
    public IReadOnlyList<Entry> Entries => entries;
    public void Append(Entry entry) => entries.Add(entry);
}
