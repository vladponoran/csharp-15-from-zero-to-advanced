// Listing 16.9: what the compiler refuses in the constructors of derived classes
Magazine magazine = new Magazine();
class Item
{
    public Item(string title) => Title = title;     // the only constructor needs a title

    public string Title { get; }
}

class Magazine : Item { }                           // CS7036: the implicit Magazine() calls base()

class Book : Item
{
    private string prefix = "Book: ";

    public Book() { }                               // CS7036: : base() is implied, and missing

    public Book(int number) : base(prefix + number) { }        // CS0120: no instance members yet

    public Book(string title) : base(this.Normalize(title)) { } // CS0027: no this yet

    private string Normalize(string text) => text.Trim();
}

class Archive
{
    private Archive() { }                           // nobody outside Archive may call it
}

class Branch : Archive { }                          // CS0122: the implicit constructor cannot call Archive()

class Pamphlet(string title) : Item(title)
{
    public Pamphlet() : base("untitled") { }        // CS8862: must chain to the primary constructor
}
