// Exercise 54.1: a second source for what the first one does not know
#:project ../../ch54/Lectern/src/Lectern.Core
#:project ../../ch54/Lectern/src/Lectern.Services
using Lectern;
using Lectern.Services;

Ean kim = Number("9780141183633"), grapes = Number("9780143039433"), harbor = Number("2000000000015"), dune = Number("9780441013593");
var service = new FixedSource(new()
{
    [kim] = new Book(kim, "Kim", 1901, "Rudyard Kipling", 368),
    [grapes] = new Incomplete("The Grapes of Wrath", null, "John Steinbeck", 464),
    [dune] = new NoAnswer("busy"),
});
var supplier = new FixedSource(new()
{
    [grapes] = new Book(grapes, "The Grapes of Wrath", 1939, "John Steinbeck", 464),
    [dune] = new Book(dune, "Dune", 1965, "Frank Herbert", 412),
});
var both = new TwoSources(service, supplier);
foreach (Ean ean in (Ean[])[kim, grapes, dune, harbor])
{
    Console.WriteLine($"{ean}: {(await both.FindAsync(ean, CancellationToken.None)).Value}");
}

static Ean Number(string digits) => (Ean)Ean.Parse(digits).Value!;

// Asks the second source if the first one has no book. If the second one does not have it either, the first answer counts.
public sealed class TwoSources(ITitleSource first, ITitleSource second) : ITitleSource
{
    public async Task<Lookup> FindAsync(Ean ean, CancellationToken token)
    {
        Lookup answer = await first.FindAsync(ean, token);
        return answer is Book || await second.FindAsync(ean, token) is not Book book ? answer : book;
    }
}

public sealed class FixedSource(Dictionary<Ean, Lookup> answers) : ITitleSource
{
    public Task<Lookup> FindAsync(Ean ean, CancellationToken token) =>
        Task.FromResult(answers.TryGetValue(ean, out Lookup answer) ? answer : new NotKnown());
}
