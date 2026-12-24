// Listing 16.12: what a derived class may not assign in the base part
Book book = new Book();

class Item
{
    protected readonly int copies;                  // readonly: only Item's constructors may assign it
    public string Title { get; } = "";              // get-only: only Item's constructors may assign it
    public string Shelf { get; init; } = "";        // init: constructors and object initializers

    public void Move() => Shelf = "B-2";            // CS8852: init outside construction, even in Item
}

class Book : Item
{
    public Book()
    {
        copies = 3;                                 // CS0191: readonly of another class
        Title = "Dune";                             // CS0200: get-only property of the base
        Shelf = "A-1";                              // fine: init, in a constructor of a derived class
    }

    public void Relabel()
    {
        Shelf = "C-3";                              // CS8852: init, but not in a constructor
    }
}
