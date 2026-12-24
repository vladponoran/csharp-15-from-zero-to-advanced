#:property PublishAot=false
// Listing 51.2: three programs that are slow for three different reasons
string patient = args is [var name] ? name : "working";
Console.WriteLine($"{patient}: process {Environment.ProcessId}");
using var time = new CancellationTokenSource(TimeSpan.FromSeconds(20));
int rounds = 0;
switch (patient)
{
    case "working":                                            // calculates all the time
        double sum = 0;
        while (!time.IsCancellationRequested)
        {
            sum += Math.Sqrt(rounds++);
        }
        break;

    case "cleaning":                                           // throws away nearly everything that it creates
        var recent = new Queue<byte[]>();
        while (!time.IsCancellationRequested)
        {
            recent.Enqueue(new byte[rounds++ % 80_000]);
            if (recent.Count > 5_000)
            {
                recent.Dequeue();
            }
        }
        break;

    case "waiting":                                            // keeps the threads of the pool busy with waiting
        while (!time.IsCancellationRequested)
        {
            _ = Task.Run(() => Thread.Sleep(500));
            rounds++;
            Thread.Sleep(5);
        }
        break;
}
Console.WriteLine($"{rounds} rounds");
