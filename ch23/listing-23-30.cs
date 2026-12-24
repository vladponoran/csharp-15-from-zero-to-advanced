// Listing 23.30: element accesses that use no extension indexer (build only)
int[] numbers = [1, 2, 3];
string text = "Dune";
Shelf shelf = new Shelf();

Console.WriteLine(numbers["first"]);    // CS0029: arrays ignore extension indexers
Console.WriteLine(text[true]);          // CS1503: so do strings
Console.WriteLine(shelf[0]);            // CS0021: two equally good extension indexers

class Shelf { }

static class Ignored
{
    extension(int[] array) { public int this[string name] => array[0]; }
    extension(string s) { public char this[bool first] => first ? s[0] : s[^1]; }
}

static class FirstChoice
{
    extension(Shelf shelf) { public string this[int position] => "first"; }
}

static class SecondChoice
{
    extension(Shelf shelf) { public string this[int position] => "second"; }
}
