// Listing 15.4: => creates a new object on every read; { get; } = and a static readonly field create one
Console.WriteLine($"Fresh: same object twice? {object.ReferenceEquals(Defaults.Fresh, Defaults.Fresh)}");
Console.WriteLine($"Kept:  same object twice? {object.ReferenceEquals(Defaults.Kept, Defaults.Kept)}");
Console.WriteLine($"Field: same object twice? {object.ReferenceEquals(Defaults.Field, Defaults.Field)}");

Defaults.Fresh.Theme = "dark";                      // changes an object that is thrown away at once
Defaults.Kept.Theme = "dark";                       // changes the one shared object
Console.WriteLine($"Fresh.Theme: {Defaults.Fresh.Theme}, Kept.Theme: {Defaults.Kept.Theme}");
Console.WriteLine($"options created: {Options.Created}");

class Options
{
    public static int Created { get; private set; }

    public Options()
    {
        Created++;
    }

    public string Theme { get; set; } = "light";
}

class Defaults
{
    public static Options Fresh => new Options();          // a property: a new object on every read
    public static Options Kept { get; } = new Options();   // an auto-property: one object, created once
    public static readonly Options Field = new Options();  // a field: one object, created once
}
