// Listing 23.14: extension properties wherever a property can appear
var shelf = new Shelf { Label = "Fiction" };        // object initializer: the extension setter
shelf.Label += " (new)";                            // compound assignment: getter, then setter
Console.WriteLine(shelf.Label);

Shelf? nothing = null;
Console.WriteLine(nothing?.Label ?? "(no shelf)");  // null-conditional access
nothing?.Label = "Ignored";                         // null-conditional assignment: no call
Shelf? found = shelf;
found?.Label = "Classics";                          // null-conditional assignment: the setter runs
Console.WriteLine(shelf.Label);

Shelf[] shelves = [new Shelf { Label = "  Poetry  " }, new Shelf()];
foreach (Shelf s in shelves)
{
    s.Label += "!";                                 // through an array element
    Console.WriteLine($"[{s.Label}]");
}

class Shelf
{
    public string Tag = "";
}

static class Extensions
{
    extension(Shelf shelf)
    {
        public string Label
        {
            get => shelf.Tag;
            set => shelf.Tag = value.Trim();
        }
    }
}
