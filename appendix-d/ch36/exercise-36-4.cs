// Exercise 36.4: a chain of continuations, with one place for the failures
foreach (string station in new[] { "north", "south", "island" })
{
    Task<string> download = Task.Run(() => Download(station));
    Task<double[]> parse = download.ContinueWith(t => t.Result.Split(' ').Select(ParseReading).ToArray(),
                                                 TaskContinuationOptions.OnlyOnRanToCompletion);
    Task<string> average = parse.ContinueWith(t => $"average {FormattableString.Invariant($"{t.Result.Average():F1}")}",
                                              TaskContinuationOptions.OnlyOnRanToCompletion);
    Task<string> report = average.ContinueWith(t => t.Status switch
    {
        TaskStatus.RanToCompletion => t.Result,
        _ => $"no average: {Cause(download, parse)}",
    });
    Console.WriteLine($"{station,-7} {report.Result} (download {download.Status}, parse {parse.Status}, average {average.Status})");
}

// The first task of the chain that failed holds the reason
static string Cause(params Task[] chain) =>
    chain.First(t => t.IsFaulted).Exception!.GetBaseException().Message;

static double ParseReading(string text) =>
    double.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out double value)
        ? value
        : throw new FormatException($"'{text}' is not a reading");

static string Download(string station)
{
    Thread.Sleep(50);
    return station switch
    {
        "north" => "20.5 21.0 22.4",
        "south" => "18.2 n/a 19.0",
        _ => throw new IOException($"no connection to {station}"),
    };
}
