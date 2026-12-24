// Listing 37.20: async work where the language has no async: constructors and properties
Catalog catalog = await Catalog.OpenAsync("central.txt");      // instead of new Catalog(...)
Console.WriteLine($"{catalog.Name}: {catalog.Titles.Count} titles");

Console.WriteLine($"average: {await catalog.AveragePages}");   // the first read starts the computation
Console.WriteLine($"again:   {await catalog.AveragePages}");   // the second gets the same task

class Catalog
{
    private Task<double>? averagePages;

    private Catalog(string name, IReadOnlyList<string> titles) => (Name, Titles) = (name, titles);

    public string Name { get; }
    public IReadOnlyList<string> Titles { get; }

    public static async Task<Catalog> OpenAsync(string file)
    {
        string[] titles = await ReadLinesAsync(file);
        return new Catalog(Path.GetFileNameWithoutExtension(file), titles);     // complete from its first moment
    }

    public Task<double> AveragePages => averagePages ??= ComputeAverageAsync();  // the task is stored, not the value

    private async Task<double> ComputeAverageAsync()
    {
        Console.WriteLine("  computing");
        await Task.Delay(50);
        return Titles.Average(t => t.Length * 100);
    }

    private static async Task<string[]> ReadLinesAsync(string file)
    {
        await Task.Delay(50);                                  // stands for reading the file
        return ["Dune", "Emma", "Persuasion", "Kim"];
    }
}
