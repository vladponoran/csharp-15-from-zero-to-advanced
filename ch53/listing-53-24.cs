// Listing 53.24: how long does it take to open the file of ten years?
#:project Lectern/src/Lectern.Core
#:project Lectern/src/Lectern.Storage
using System.Diagnostics;
using System.Globalization;
using Lectern;
using Lectern.Storage;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const string folder = "listing-53-24-files";                                   // created here, and deleted at the end
Directory.CreateDirectory(folder);
string path = Path.Combine(folder, "events.jsonl");
DateTimeOffset start = new(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);

// 20,000 titles with one copy each, 5,000 members, and 200,000 loans, all of them returned
using (var writer = new StreamWriter(path))
{
    writer.Write("""{"format":"lectern","version":1}""" + "\n");
    for (int i = 1; i <= 20_000; i++)
    {
        string digits = $"29{i:0000000000}";
        int sum = digits.Select((c, position) => (c - '0') * (position % 2 == 0 ? 1 : 3)).Sum();
        string ean = $"{digits}{(10 - sum % 10) % 10}";
        Write($$"""{"event":"title added","title":{"type":"book","author":"Author {{i % 3000}}","pages":300,"ean":"{{ean}}","name":"Title {{i}}","year":2000} },{"event":"copy added","copy":{{i}},"ean":"{{ean}}"}""", 0);
    }
    for (int i = 1; i <= 5_000; i++)
    {
        Write($$"""{"event":"member joined","member":{{i}},"name":"Member {{i}}","kind":"adult","until":"2037-03-01"}""", 0);
    }
    for (int i = 0; i < 200_000; i++)
    {
        int day = i / 55, copy = 1 + i % 20_000;
        Write($$"""{"event":"copy lent","copy":{{copy}},"member":{{1 + i % 5_000}},"due":"{{new DateOnly(2027, 3, 1).AddDays(day + 21):yyyy-MM-dd}}"}""", day);
        Write($$"""{"event":"copy returned","copy":{{copy}}}""", day + 10);
    }

    void Write(string events, int day) => writer.Write($$"""{"at":"{{start.AddDays(day):yyyy-MM-dd'T'HH:mm:sszzz}}","events":[{{events}}] }""" + "\n");
}
Console.WriteLine($"file:       {new FileInfo(path).Length / 1_000_000.0:0.0} MB");

for (int round = 1; round <= 3; round++)
{
    long begin = Stopwatch.GetTimestamp();
    using var file = (EventFile)EventFile.Open(path).Value!;
    TimeSpan read = Stopwatch.GetElapsedTime(begin);
    begin = Stopwatch.GetTimestamp();
    var desk = (Desk)Desk.Open(file, new Rulebook(new Policy()), TimeProvider.System).Value!;
    TimeSpan replayed = Stopwatch.GetElapsedTime(begin);
    begin = Stopwatch.GetTimestamp();
    int hits = desk.Library.Find("title 77").Count();
    TimeSpan searched = Stopwatch.GetElapsedTime(begin);
    begin = Stopwatch.GetTimestamp();
    desk.Handle(new Lend(new CopyId(round), new MemberId(1)));
    TimeSpan lent = Stopwatch.GetElapsedTime(begin);
    Console.WriteLine($"round {round}:    {desk.History.Count} entries read in {read.TotalMilliseconds:0} ms, applied in {replayed.TotalMilliseconds:0} ms, "
        + $"{hits} hits in {searched.TotalMilliseconds:0} ms, one loan in {lent.TotalMilliseconds:0.0} ms");
}
Directory.Delete(folder, recursive: true);
