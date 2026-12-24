// Listing 38.2: a token is passed on, from method to method
using System.Diagnostics;

string[] titles = ["Dune", "Emma", "Kim", "Persuasion"];
using var source = new CancellationTokenSource();
await MeasureAsync("the token is passed on", IndexAsync(titles, source.Token), source);

using var second = new CancellationTokenSource();
await MeasureAsync("a method forgets the token", ForgetfulIndexAsync(titles, second.Token), second);

static async Task MeasureAsync(string label, Task<int> work, CancellationTokenSource source)
{
    var watch = Stopwatch.StartNew();
    Console.WriteLine($"{label}:");
    await Task.Delay(300);
    source.Cancel();
    try
    {
        Console.WriteLine($"  {await work} words, as if nobody had asked");
    }
    catch (OperationCanceledException e)
    {
        Console.WriteLine($"  {e.GetType().Name}, from our token: {e.CancellationToken == source.Token}");
    }
    Console.WriteLine($"  the work ended after about {About(watch)} ms");
}

static async Task<int> IndexAsync(string[] titles, CancellationToken token = default)
{
    int words = 0;
    foreach (string title in titles)
    {
        string text = await DownloadAsync(title, token);       // a wait: pass the token on
        words += CountWords(text, token);
    }
    return words;
}

static async Task<int> ForgetfulIndexAsync(string[] titles, CancellationToken token = default)
{
    int words = 0;
    foreach (string title in titles)
    {
        words += CountWords(await DownloadAsync(title));       // compiles: the token is optional
    }
    return words;
}

static async Task<string> DownloadAsync(string title, CancellationToken token = default)
{
    await Task.Delay(200, token);                              // ends early, with an exception, when asked
    return $"the text of {title} goes here";
}

static int CountWords(string text, CancellationToken token = default)
{
    int words = 0;
    foreach (string word in text.Split(' '))
    {
        token.ThrowIfCancellationRequested();                  // a computation: look regularly
        words++;
    }
    return words;
}

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;     // rounded
