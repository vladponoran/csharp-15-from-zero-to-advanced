// Listing 38.15: one progress bar for a job of several steps, and not too many reports
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int shown = 0;
var screen = new Direct<double>(part =>
{
    shown++;
    Console.WriteLine($"  [{new string('#', (int)Math.Round(part * 20)),-20}] {part,4:P0}");
});
await ImportAsync(screen);
Console.WriteLine($"the screen was updated {shown} times");

static async Task ImportAsync(IProgress<double> progress)
{
    var steps = new Steps(progress, 0.25);                     // at most one report for each quarter
    await WorkAsync(1_000, steps.Part(0.0, 0.8));              // the download: the first 80 percent
    await WorkAsync(200, steps.Part(0.8, 1.0));                // the import: the rest
}

// Reports from 0 to 1, and knows nothing about the other steps
static async Task WorkAsync(int items, IProgress<double> progress)
{
    for (int i = 1; i <= items; i++)
    {
        if (i % 100 == 0)
        {
            await Task.Delay(5);
        }
        progress.Report((double)i / items);
    }
}

class Steps(IProgress<double> target, double step)
{
    private readonly double step = step;
    private double next = step;

    // A smaller scale inside the whole one
    public IProgress<double> Part(double from, double to) => new Direct<double>(value => Forward(from + value * (to - from)));

    private void Forward(double value)
    {
        if (value >= next || value >= 1)
        {
            target.Report(value);
            next = (Math.Floor(value / step) + 1) * step;
        }
    }
}

class Direct<T>(Action<T> handler) : IProgress<T>
{
    public void Report(T value) => handler(value);
}
