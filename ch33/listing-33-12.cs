// Listing 33.12: asynchronous lambdas in async LINQ, and stopping a query with a CancellationToken
using System.Runtime.CompilerServices;

string[] titles = ["Dune", "Emma", "Kim", "Ulysses", "Beloved", "Ivanhoe", "Lavinia", "Persuasion"];

// An asynchronous check: is the book on the shelf? Answering takes a request to another service
async ValueTask<bool> IsOnShelfAsync(string title, CancellationToken token)
{
    await Task.Delay(20, token);
    return title.Length % 2 == 1;
}

// Where accepts a lambda that returns ValueTask<bool> and receives a CancellationToken
var available = titles.ToAsyncEnumerable().Where(async (t, token) => await IsOnShelfAsync(t, token));
Console.WriteLine($"on the shelf: {string.Join(", ", await available.ToListAsync())}");

// Select can await too: each title is turned into a line after its own request
var lines = titles.ToAsyncEnumerable().Take(3).Select(async (t, token) =>
{
    bool onShelf = await IsOnShelfAsync(t, token);
    return $"{t}: {(onShelf ? "on the shelf" : "on loan")}";
});
await foreach (string line in lines)
{
    Console.WriteLine(line);
}

// Cancellation: WithCancellation passes a token to the source; cancelling it stops the source at its next wait
async IAsyncEnumerable<string> Feed([EnumeratorCancellation] CancellationToken token = default)
{
    foreach (string title in titles)
    {
        await Task.Delay(20, token);
        yield return title;
    }
}
var cts = new CancellationTokenSource();
int received = 0;
try
{
    await foreach (string title in Feed().WithCancellation(cts.Token))
    {
        Console.WriteLine($"received {title}");
        if (++received == 3)
        {
            cts.Cancel();                          // we have enough: ask the source to stop
        }
    }
}
catch (OperationCanceledException e)
{
    Console.WriteLine($"stopped after {received}: {e.GetType().Name}");
}

// The operators that return a single value take the token as their last argument
var expired = new CancellationTokenSource();
expired.Cancel();
try
{
    Console.WriteLine(await Feed().CountAsync(expired.Token));
}
catch (OperationCanceledException e)
{
    Console.WriteLine($"CountAsync with a cancelled token: {e.GetType().Name}");
}
