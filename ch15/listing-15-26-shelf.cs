// Listing 15.26, second file: the class Shelf
class Shelf(string name)
{
    private string[] titles = new string[4];
    private int count;

    public void Add(string title)
    {
        titles[count] = title;
        count++;
    }

    public string Describe() => $"{name}: {string.Join(", ", titles[..count])}";
}
