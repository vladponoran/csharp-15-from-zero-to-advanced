// Exercise 37.2: the chain of exercise 36.4, with await
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] stations = ["north", "south", "island"];
foreach (string report in await Task.WhenAll(stations.Select(ReportAsync)))
{
    Console.WriteLine(report);
}

static async Task<string> ReportAsync(string station)
{
    try
    {
        string line = await DownloadAsync(station);
        double[] readings = [.. line.Split(' ').Select(ParseReading)];
        return $"{station,-7} average {readings.Average():F1}";
    }
    catch (Exception e) when (e is IOException or FormatException)
    {
        return $"{station,-7} no average: {e.Message}";
    }
}

static double ParseReading(string text) =>
    double.TryParse(text, out double value) ? value : throw new FormatException($"'{text}' is not a reading");

static async Task<string> DownloadAsync(string station)
{
    await Task.Delay(50);
    return station switch
    {
        "north" => "20.5 21.0 22.4",
        "south" => "18.2 n/a 19.0",
        _ => throw new IOException($"no connection to {station}"),
    };
}
