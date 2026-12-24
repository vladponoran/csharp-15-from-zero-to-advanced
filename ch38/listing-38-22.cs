// Listing 38.22: await using: closing that has to wait
var disk = new List<string>();

await using (var report = new ReportWriter("report", disk))
{
    await report.WriteAsync("Dune");
    await report.WriteAsync("Emma");
    await report.WriteAsync("Kim");
    Console.WriteLine($"in the block:    {disk.Count} lines on the disk");
}
Console.WriteLine($"after the block: {disk.Count} lines on the disk");

await CopyAsync(disk);
Console.WriteLine($"in the end:      {string.Join(", ", disk)}");

static async Task CopyAsync(List<string> disk)
{
    await using var first = new ReportWriter("first", disk);   // the declaration: closed at the end of the method
    await using var second = new ReportWriter("second", disk);
    await first.WriteAsync("Persuasion");
    await second.WriteAsync("Ulysses");
    Console.WriteLine("the end of the method");
}

// Collects lines and writes them two at a time; what is left is written when it is closed
sealed class ReportWriter(string name, List<string> disk) : IAsyncDisposable
{
    private readonly List<string> buffer = [];
    private bool closed;

    public async Task WriteAsync(string line, CancellationToken token = default)
    {
        ObjectDisposedException.ThrowIf(closed, this);
        buffer.Add(line);
        if (buffer.Count == 2)
        {
            await FlushAsync(token);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (closed)
        {
            return;                                            // closing twice is allowed and does nothing
        }
        closed = true;
        await FlushAsync(CancellationToken.None);
        Console.WriteLine($"  {name} is closed");
    }

    private async Task FlushAsync(CancellationToken token)
    {
        await Task.Delay(20, token);                           // stands for writing to the disk
        disk.AddRange(buffer);
        buffer.Clear();
    }
}
