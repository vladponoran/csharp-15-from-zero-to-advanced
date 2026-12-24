// Listing 37.13: Task.WhenAll, with results of one type and of several
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] titles = ["Dune", "Emma", "Persuasion", "Kim"];
var watch = Stopwatch.StartNew();

var inTurn = new List<int>();
foreach (string title in titles)
{
    inTurn.Add(await PagesAsync(title));                       // the next request starts when this one has ended
}
Report("a loop with await", string.Join(" ", inTurn));

int[] pages = await Task.WhenAll(titles.Select(PagesAsync));   // WhenAll walks the query, which starts every request
Report("Task.WhenAll", string.Join(" ", pages));

// Results of different types: start, wait for all, then take each result
Task<int> dune = PagesAsync("Dune");
Task<string> author = AuthorAsync("Dune");
Task<bool> available = IsAvailableAsync("Dune");
await Task.WhenAll(dune, author, available);
Report("three types", $"{await author}, {await dune} pages, available: {await available}");

Console.WriteLine($"WhenAll of nothing: {Task.WhenAll().Status}");

void Report(string label, string text)
{
    Console.WriteLine($"{label,-18} about {watch.ElapsedMilliseconds / 100 * 100,3} ms: {text}");
    watch.Restart();
}

static async Task<int> PagesAsync(string title)
{
    await Task.Delay(300 - title.Length * 10);                 // longer titles answer sooner
    return title.Length * 103;
}

static async Task<string> AuthorAsync(string title) { await Task.Delay(150); return "Herbert"; }
static async Task<bool> IsAvailableAsync(string title) { await Task.Delay(200); return true; }
