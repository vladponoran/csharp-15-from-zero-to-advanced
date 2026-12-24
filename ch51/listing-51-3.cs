#:property PublishAot=false
// Listing 51.3: a program that publishes its own numbers
using System.Diagnostics.Metrics;

using var meter = new Meter("Example.Desk");
Counter<int> loans = meter.CreateCounter<int>("desk.loans", unit: "{loan}", description: "Books that were lent");
Histogram<double> duration = meter.CreateHistogram<double>("desk.duration", unit: "ms", description: "How long a reader waited");
var line = new Queue<string>();
meter.CreateObservableGauge("desk.line", () => line.Count, unit: "{reader}", description: "Readers in the line");

var random = new Random(51);
long end = Environment.TickCount64 + 20_000;
while (Environment.TickCount64 < end)
{
    line.Enqueue("a reader");
    if (random.Next(10) > 0)
    {
        int wait = random.Next(5, 40);
        await Task.Delay(wait);
        line.Dequeue();
        loans.Add(1, KeyValuePair.Create("kind", (object?)(random.Next(4) == 0 ? "magazine" : "book")));
        duration.Record(wait);
    }
}
