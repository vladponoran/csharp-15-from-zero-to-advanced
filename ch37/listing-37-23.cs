// Listing 37.23: async void: no task, no way to wait, and an exception that ends the process
var titles = new List<string> { "Dune", "Emma" };
titles.ForEach(async title =>                                  // ForEach takes an Action<string>: async void
{
    await Task.Delay(50);
    Console.WriteLine($"  saved {title}");
});
Console.WriteLine("ForEach has returned, nothing is saved yet");
await Task.Delay(200);

foreach (string title in titles)                               // the correct form: the loop can await
{
    await SaveAsync(title);
}

try
{
    SaveAndForget("");
    Console.WriteLine("the call returned normally");
    await Task.Delay(5_000);                                   // the process ends long before that
    Console.WriteLine("this line is never reached");
}
catch (ArgumentException)
{
    Console.WriteLine("neither is this one");
}

static async Task SaveAsync(string title)
{
    await Task.Delay(10);
    ArgumentException.ThrowIfNullOrEmpty(title);
    Console.WriteLine($"  saved {title} with await");
}

static async void SaveAndForget(string title) => await SaveAsync(title);
