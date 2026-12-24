using System.Globalization;

var shelf = new Shelf("Poetry");
shelf.Add("  odes ");
Console.WriteLine(shelf.Label());

public class Shelf
{
    private readonly string name;
    private readonly List<string> titles = [];

    public Shelf(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        this.name = name;
    }

    public void Add(string title)
    {
        title = title.Trim();
        if (titles.Count > 0 && titles.Last() == title)
        {
            return;
        }
        titles.Add(title);
    }

    public string Label() => $"{name.ToUpper(CultureInfo.InvariantCulture)}: {titles.Count} titles, first letter {FirstLetter(titles[0])}";

    private static string FirstLetter(string title) => title[..1];

    public async Task SaveAsync(string path, CancellationToken token)
    {
        using var file = new StreamWriter(path);
        await file.WriteAsync(Label());
        await Task.Delay(10, token);
    }
}
