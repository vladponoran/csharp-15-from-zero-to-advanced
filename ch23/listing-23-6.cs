// Listing 23.6: instance methods come first
Box box = new Box();

// The instance Put(object) applies, so the better extension Put(string) is never considered
Console.WriteLine(box.Put("a book"));

// The instance Take(string) does not apply to an int, so the extension is used
Console.WriteLine(box.Take(3));

// A class does not inherit default interface methods (section 18.3)
IPriced asInterface = new Pen();
Pen asPen = new Pen();
Console.WriteLine($"through IPriced: {asInterface.Label()}");
Console.WriteLine($"through Pen:     {asPen.Label()}");

class Box
{
    public string Put(object item) => "instance Put(object)";
    public string Take(string name) => "instance Take(string)";
}

interface IPriced
{
    decimal Price { get; }
    string Label() => "default interface method";
}

class Pen : IPriced
{
    public decimal Price => 2.50m;
}

static class Extensions
{
    public static string Put(this Box box, string item) => "extension Put(string)";
    public static string Take(this Box box, int count) => "extension Take(int)";
    public static string Label(this IPriced item) => "extension method";
}
