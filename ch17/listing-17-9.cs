// Listing 17.9: The fragile base class: an override that depends on how the base is written
Shelf shelf = new CountingShelf();
shelf.Add("Dune");
shelf.AddRange(["Emma", "Ulysses"]);
Console.WriteLine($"Titles on the shelf: {shelf.Count}, additions counted: {((CountingShelf)shelf).Added}");

class Shelf
{
    private string[] titles = new string[8];

    public int Count { get; private set; }

    public virtual void Add(string title)
    {
        if (Count == titles.Length)
        {
            Array.Resize(ref titles, titles.Length * 2);
        }
        titles[Count++] = title;
    }

    // Version 1 of the base class: AddRange calls the virtual Add for each title
    public virtual void AddRange(string[] newTitles)
    {
        foreach (string title in newTitles)
        {
            Add(title);
        }
    }
}

class CountingShelf : Shelf
{
    public int Added { get; private set; }

    public override void Add(string title)
    {
        Added++;
        base.Add(title);
    }

    public override void AddRange(string[] newTitles)
    {
        Added += newTitles.Length;
        base.AddRange(newTitles);     // calls Add again for every title, counting it twice
    }
}
