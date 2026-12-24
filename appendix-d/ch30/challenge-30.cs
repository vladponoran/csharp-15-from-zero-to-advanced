// Challenge 30: a small reactive library: streams of events composed with higher-order functions
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var readings = new EventStream<double>();                         // temperatures in °C, as they arrive

EventStream<double> valid = readings.Filter(c => c is > -50 and < 60);
EventStream<string> fahrenheit = valid.Map(c => $"{c * 9 / 5 + 32:0.0} °F");
EventStream<double> changes = valid.Pairwise().Map(p => p.Current - p.Previous);
EventStream<double> averages = valid.Buffer(3).Map(Average);

Action stopF = fahrenheit.Subscribe(f => Console.WriteLine($"  display: {f}"));
changes.Subscribe(d => Console.WriteLine($"  trend: {d:+0.0;-0.0;0.0}"));
averages.Subscribe(a => Console.WriteLine($"  average of the last 3: {a:0.00}"));
EventStream<double> alerts = valid.Filter(c => c > 22.5).Merge(readings.Filter(c => c >= 60));
alerts.Subscribe(c => Console.WriteLine($"  alert: {c}"));

double[] values = [21.0, 21.5, 999, 23.0, 22.0, 20.5];
foreach (double value in values)
{
    Console.WriteLine($"reading {value}:");
    readings.Publish(value);
    if (value == 23.0)
    {
        stopF();                                                  // the display unsubscribes
    }
}

static double Average(IReadOnlyList<double> items)
{
    double sum = 0;
    foreach (double item in items)
    {
        sum += item;
    }
    return sum / items.Count;
}

sealed class EventStream<T>
{
    private event Action<T>? Next;

    public Action Subscribe(Action<T> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        Next += handler;
        bool active = true;
        return () =>
        {
            if (active)
            {
                active = false;
                Next -= handler;
            }
        };
    }

    public void Publish(T value) => Next?.Invoke(value);
}

static class Streams
{
    extension<T>(EventStream<T> source)
    {
        public EventStream<T> Filter(Func<T, bool> keep)
        {
            var result = new EventStream<T>();
            source.Subscribe(value =>
            {
                if (keep(value))
                {
                    result.Publish(value);
                }
            });
            return result;
        }

        public EventStream<TResult> Map<TResult>(Func<T, TResult> transform)
        {
            var result = new EventStream<TResult>();
            source.Subscribe(value => result.Publish(transform(value)));
            return result;
        }

        public EventStream<(T Previous, T Current)> Pairwise()
        {
            var result = new EventStream<(T, T)>();
            bool hasPrevious = false;
            T previous = default!;
            source.Subscribe(value =>
            {
                if (hasPrevious)
                {
                    result.Publish((previous, value));
                }
                previous = value;                                 // state kept in the closure
                hasPrevious = true;
            });
            return result;
        }

        public EventStream<IReadOnlyList<T>> Buffer(int size)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
            var result = new EventStream<IReadOnlyList<T>>();
            List<T> buffer = [];
            source.Subscribe(value =>
            {
                buffer.Add(value);
                if (buffer.Count == size)
                {
                    result.Publish(buffer.ToArray());             // a copy: the buffer is reused
                    buffer.Clear();
                }
            });
            return result;
        }

        public EventStream<T> Merge(EventStream<T> other)
        {
            var result = new EventStream<T>();
            source.Subscribe(result.Publish);                     // a method group as handler
            other.Subscribe(result.Publish);
            return result;
        }
    }
}
