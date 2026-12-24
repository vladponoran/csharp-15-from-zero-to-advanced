// Exercise 54.2: several copies of a new title, and only one question
#:project ../../ch54/Lectern/src/Lectern.Core
#:project ../../ch54/Lectern/src/Lectern.Services
using System.Collections.Concurrent;
using Lectern;
using Lectern.Services;

Ean kim = (Ean)Ean.Parse("9780141183633").Value!;
foreach (bool shared in (bool[])[false, true])
{
    var service = new SlowSource(new Book(kim, "Kim", 1901, "Rudyard Kipling", 368));
    ITitleSource source = shared ? new SharedQuestions(service) : service;
    var desk = (Desk)Desk.Open(new ListStore(), new Rulebook(new Policy()), TimeProvider.System).Value!;
    await using var front = new FrontDesk(desk);
    await using var intake = new Intake(front, source, workers: 4);
    for (int i = 0; i < 3; i++)
    {
        await intake.ScanAsync(kim);
    }
    for (int i = 0; i < 3; i++)
    {
        await intake.News.ReadAsync();
    }
    Library library = await front.AskAsync(desk => desk.Library);
    Console.WriteLine($"shared: {shared}, questions: {service.Questions}, titles: {library.Titles.Count}, copies: {library.Copies.Count}");
}

// Whoever asks for a number that is already being asked for gets the same answer.
public sealed class SharedQuestions(ITitleSource inner) : ITitleSource
{
    private readonly ConcurrentDictionary<Ean, Lazy<Task<Lookup>>> open = new();

    public async Task<Lookup> FindAsync(Ean ean, CancellationToken token)
    {
        Lazy<Task<Lookup>> question = open.GetOrAdd(ean, _ => new Lazy<Task<Lookup>>(() => inner.FindAsync(ean, token)));
        try
        {
            return await question.Value;
        }
        finally
        {
            open.TryRemove(KeyValuePair.Create(ean, question));                 // only this question, and not a newer one
        }
    }
}

public sealed class SlowSource(Book book) : ITitleSource
{
    private int questions;

    public int Questions => questions;

    public async Task<Lookup> FindAsync(Ean ean, CancellationToken token)
    {
        Interlocked.Increment(ref questions);
        await Task.Delay(200, token);
        return book;
    }
}

internal sealed class ListStore : IEventStore
{
    private readonly List<Entry> entries = [];
    public IReadOnlyList<Entry> Entries => entries;
    public void Append(Entry entry) => entries.Add(entry);
}
