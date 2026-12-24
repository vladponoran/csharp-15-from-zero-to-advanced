// Listing 38.13: progress goes through an interface; who implements it decides where and when it is shown
Console.WriteLine("a class of our own:");
var direct = new Direct<Copied>(p => Console.WriteLine($"  {p.Files} of {p.Total}, last: {p.Last}"));
await CopyAsync(["a.txt", "b.txt", "c.txt"], direct);
Console.WriteLine("  copied");

Console.WriteLine("Progress<T> in a console program:");
IProgress<int> pooled = new Progress<int>(n => Console.Write($" {n}"));            // each report is a work item of the pool
for (int n = 1; n <= 8; n++)
{
    pooled.Report(n);
}
Console.Write(" [all reported]");
await Task.Delay(200);
Console.WriteLine();

await CopyAsync(["a.txt"], null);                              // nobody is interested
IProgress<string> texts = new Direct<object>(o => Console.WriteLine($"contravariant: {o}"));
texts.Report("a consumer of objects accepts strings");

static async Task CopyAsync(string[] files, IProgress<Copied>? progress, CancellationToken token = default)
{
    for (int i = 0; i < files.Length; i++)
    {
        await Task.Delay(20, token);
        progress?.Report(new Copied(i + 1, files.Length, files[i]));
    }
}

readonly record struct Copied(int Files, int Total, string Last);          // a value: nobody can change it afterwards

// Calls the handler at once, on the thread that reports
class Direct<T>(Action<T> handler) : IProgress<T>
{
    public void Report(T value) => handler(value);
}
