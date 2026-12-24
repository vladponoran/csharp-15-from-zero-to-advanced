// Listing 38.6: a token for a class that has never heard of tokens
var scanner = new Scanner();
Console.WriteLine($"page 1: {await scanner.ScanAsync(1, CancellationToken.None)}");

using var source = new CancellationTokenSource();
Task<string> second = scanner.ScanAsync(2, source.Token);
source.Cancel();
try
{
    Console.WriteLine($"page 2: {await second}");
}
catch (OperationCanceledException)
{
    Console.WriteLine($"page 2: {second.Status}");
}
Console.WriteLine($"page 3: {await scanner.ScanAsync(3, CancellationToken.None)}");

static class ScannerExtensions
{
    extension(Scanner scanner)
    {
        public async Task<string> ScanAsync(int page, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();              // do not even start
            var done = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            scanner.Start(page, text => done.TrySetResult(text));
            using (token.Register(() =>
            {
                scanner.Abort();                               // stops the device...
                done.TrySetCanceled(token);                    // ...and completes the task as Canceled
            }))
            {
                return await done.Task;                        // the registration ends with the operation
            }
        }
    }
}

// An old driver: it reports its result to a callback, and Abort stops it without any report
class Scanner
{
    private Timer? timer;

    public void Start(int page, Action<string> finished) =>
        timer = new Timer(_ => finished($"text of page {page}"), null, 100, Timeout.Infinite);

    public void Abort()
    {
        timer?.Dispose();
        Console.WriteLine("  the scanner was told to stop");
    }
}
