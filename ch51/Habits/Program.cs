var shelf = new Shelf("Poetry");
shelf.Add("  odes ");
Console.WriteLine(shelf.Label());

public class Shelf
{
    private readonly string name;
    private readonly List<string> titles = [];

    public Shelf(string name)
    {
        if (name == null)
        {
            throw new ArgumentNullException("the name is missing");
        }
        this.name = name;
    }

    public void Add(string title)
    {
        title.Trim();
        if (titles.Any() && titles.Last() == title)
        {
            return;
        }
        titles.Add(title);
    }

    public string Label() => $"{name.ToUpper()}: {titles.Count()} titles, first letter {FirstLetter(titles[0])}";

    private string FirstLetter(string title) => title.Substring(0, 1);

    public async Task SaveAsync(string path, CancellationToken token)
    {
        using var file = new StreamWriter(path);
        await file.WriteAsync(Label());
        await Task.Delay(10);
    }
}
