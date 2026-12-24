// Exercise 33.4: async LINQ over a stream of sensor readings
using System.Globalization;
using System.Runtime.CompilerServices;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double[] temperatures = [21.5, 22.0, 35.2, 22.4, -40.0, 23.1, 23.8, 24.0, 24.6, 25.1];

async IAsyncEnumerable<double> Readings(string sensor, [EnumeratorCancellation] CancellationToken token = default)
{
    foreach (double t in temperatures)
    {
        await Task.Delay(10, token);
        yield return sensor == "B" ? t + 0.5 : t;
    }
}

// (a) Valid readings (between -30 and 30), rounded, the first five
var valid = Readings("A").Where(t => t is > -30 and < 30).Select(t => Math.Round(t)).Take(5);
Console.WriteLine($"(a) {string.Join(" ", await valid.ToListAsync())}");

// (b) An asynchronous check for each reading: is it confirmed by a second service?
async ValueTask<bool> ConfirmAsync(double t, CancellationToken token)
{
    await Task.Delay(5, token);
    return t < 30;
}
var confirmed = Readings("A").Where(async (t, token) => await ConfirmAsync(t, token));
Console.WriteLine($"(b) confirmed: {await confirmed.CountAsync()} of {temperatures.Length}, highest {await confirmed.MaxAsync()}");

// (c) Average and minimum of the valid readings
Console.WriteLine($"(c) average {await Readings("A").Where(t => t is > -30 and < 30).AverageAsync():0.00}, minimum {await Readings("A").Where(t => t is > -30 and < 30).MinAsync()}");

// (d) Two sensors zipped: the difference reading by reading
var differences = Readings("A").Zip(Readings("B"), (a, b) => b - a).Take(3);
Console.WriteLine($"(d) {string.Join(" ", await differences.ToListAsync())}");

// (e) Stop after the first reading above 30: cancel the token, the source stops at its next wait
var cts = new CancellationTokenSource();
int seen = 0;
try
{
    await foreach (double t in Readings("A").WithCancellation(cts.Token))
    {
        seen++;
        if (t > 30)
        {
            Console.WriteLine($"(e) alarm at reading {seen}: {t}");
            cts.Cancel();
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine($"(e) stopped after {seen} readings");
}

// (f) The same stop without cancellation: TakeWhile ends the enumeration and disposes the source
var untilAlarm = Readings("A").TakeWhile(t => t <= 30);
Console.WriteLine($"(f) before the alarm: {string.Join(" ", await untilAlarm.ToArrayAsync())}");
