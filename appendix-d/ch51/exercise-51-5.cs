#:property PublishAot=false
// Exercise 51.5: a cinema that publishes its numbers, and a listener inside of the same program
using System.Diagnostics.Metrics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
using var meter = new Meter("Example.Cinema");
Counter<int> tickets = meter.CreateCounter<int>("cinema.tickets", "{ticket}");
Histogram<double> duration = meter.CreateHistogram<double>("cinema.duration", "ms");
int free = 120;
meter.CreateObservableGauge("cinema.free", () => free, "{seat}");

using var summary = new Summary("Example.Cinema");
var random = new Random(51);
for (int i = 0; i < 40; i++)
{
    int seats = random.Next(1, 5);
    string kind = random.Next(3) == 0 ? "child" : "adult";
    tickets.Add(seats, KeyValuePair.Create("kind", (object?)kind));
    duration.Record(i == 7 ? 900 : random.Next(20, 60));                       // one customer looks for the purse
    free -= seats;
}
summary.Print();

// Without tags, all the measurements of an instrument are kept together; with a tag, each value has a sum of its own.
public sealed class Summary : IDisposable
{
    private readonly MeterListener listener = new();
    private readonly SortedDictionary<string, double> sums = new(StringComparer.Ordinal);
    private readonly List<double> durations = [];

    public Summary(string meterName)
    {
        listener.InstrumentPublished = (instrument, me) =>
        {
            if (instrument.Meter.Name == meterName)
            {
                me.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<int>((instrument, value, tags, _) =>
        {
            string name = instrument.Name + string.Concat(tags.ToArray().Select(tag => $" [{tag.Key}={tag.Value}]"));
            sums[name] = instrument is ObservableGauge<int> ? value : sums.GetValueOrDefault(name) + value;
        });
        listener.SetMeasurementEventCallback<double>((_, value, _, _) => durations.Add(value));
        listener.Start();
    }

    public void Print()
    {
        listener.RecordObservableInstruments();                                // the gauges are asked only now
        foreach (var (name, sum) in sums)
        {
            Console.WriteLine($"{name,-30} {sum,6}");
        }
        durations.Sort();
        Console.WriteLine($"{"duration, average",-30} {durations.Average(),6:0.0}");
        Console.WriteLine($"{"duration, half of them until",-30} {durations[(durations.Count - 1) / 2],6:0.0}");
        Console.WriteLine($"{"duration, 95 % of them until",-30} {durations[(int)Math.Ceiling(durations.Count * 0.95) - 1],6:0.0}");
    }

    public void Dispose() => listener.Dispose();
}
