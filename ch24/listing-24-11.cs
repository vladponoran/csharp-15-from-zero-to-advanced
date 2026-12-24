// Listing 24.11: generic types in an inheritance hierarchy
var titles = new TitleShelf();
titles.Add("Emma");
titles.Add("Dune");
Console.WriteLine(titles.Describe());

var labeled = new LabeledShelf<int>("years");
labeled.Add(1965);
labeled.Add(1854);
Console.WriteLine(labeled.Describe());

Container box = new Crate<DateOnly>(new DateOnly(2027, 1, 6));
Console.WriteLine(box.Describe());

class Container
{
    public virtual string Describe() => "a container";
}

class Crate<T>(T content) : Container                  // generic class, non-generic base
{
    public override string Describe() => $"a crate with a {typeof(T).Name}: {content:yyyy-MM-dd}";
}

class Shelf<T>
{
    protected T[] items = new T[4];
    protected int count;

    public void Add(T item) => items[count++] = item;

    public virtual string Describe() => $"a shelf of {count} {typeof(T).Name} items";
}

class TitleShelf : Shelf<string>                      // closed base: T is string here
{
    public override string Describe()
    {
        string longest = "";
        for (int i = 0; i < count; i++)
        {
            if (items[i].Length > longest.Length)       // items is a string[] in this class
            {
                longest = items[i];
            }
        }
        return base.Describe() + $", longest title: {longest}";
    }
}

class LabeledShelf<T>(string label) : Shelf<T>         // open base: the T is passed on
{
    public override string Describe() => $"{label}: " + base.Describe();
}
