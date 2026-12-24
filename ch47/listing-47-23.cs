// Listing 47.23: what the compiler refuses in an attribute (build only)
[Label("one")]
class Book
{
    [Label("a property")]                                      // only for classes and methods
    public string Title { get; set; } = "";

    [Label("first"), Label("second")]                          // not twice
    public void Read() { }

    [Label(DateTime.Now.ToString())]                           // not a constant
    public void Open() { }

    [Label("price", Price = 9.5m)]                             // decimal is not allowed
    public void Sell() { }

    [Label]                                                    // the text is missing
    public void Close() { }

    [Label("size", Pages = 3)]                                 // there is no such property
    public void Measure() { }

    [Label("code", Code = 5)]                                  // it cannot be set
    public void Mark() { }

    [Book]                                                     // a class, but not an attribute
    public void Copy() { }

    [Labels("many")]                                           // unknown
    public void Sort() { }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
class LabelAttribute(string text) : Attribute
{
    public string Text { get; } = text;
    public decimal Price { get; set; }
    public int Code { get; }
}

class Program { static void Main() { } }
