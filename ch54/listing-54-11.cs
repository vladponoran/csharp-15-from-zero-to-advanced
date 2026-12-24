#!/usr/bin/env dotnet
#:project Lectern/src/Lectern.Core
#:project Lectern/src/Lectern.Services
#:include ../ch45/LocalServer.cs
#:include StandIn.cs
// Listing 54.11: eleven new books, and one, two, four or eight workers
using System.Diagnostics;
using System.Globalization;
using Lectern;
using Lectern.Services;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
await using LocalServer server = StandIn.Start(latency: TimeSpan.FromMilliseconds(400));
Ean[] numbers = [.. StandIn.Numbers.Select(number => (Ean)Ean.Parse(number).Value!)];

Console.WriteLine($"{numbers.Length} new titles, an answer takes 0.4 s");
foreach (double distance in (double[])[0, 0.1])
{
    foreach (int workers in (int[])[1, 2, 4, 8])
    {
        Console.WriteLine($"{distance:0.0} s between two questions, workers: {workers}, time: {await MeasureAsync(workers, TimeSpan.FromSeconds(distance)):0.0} s");
    }
}

async Task<double> MeasureAsync(int workers, TimeSpan distance)
{
    using var network = new SocketsHttpHandler();
    var source = OpenLibrary.Create(network, TimeProvider.System, server.Address, distance);
    var desk = (Desk)Desk.Open(new ListStore(), new Rulebook(new Policy()), TimeProvider.System).Value!;
    await using var front = new FrontDesk(desk);
    await using var intake = new Intake(front, source, workers);

    long begin = Stopwatch.GetTimestamp();
    foreach (Ean number in numbers)
    {
        await intake.ScanAsync(number);
    }
    for (int i = 0; i < numbers.Length; i++)
    {
        await intake.News.ReadAsync();
    }
    return Stopwatch.GetElapsedTime(begin).TotalSeconds;
}

internal sealed class ListStore : IEventStore
{
    private readonly List<Entry> entries = [];
    public IReadOnlyList<Entry> Entries => entries;
    public void Append(Entry entry) => entries.Add(entry);
}
