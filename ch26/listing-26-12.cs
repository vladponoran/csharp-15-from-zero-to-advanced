// Listing 26.12: what a key needs from Equals and GetHashCode
var noHash = new Dictionary<IsbnNoHash, string>();
noHash[new IsbnNoHash("978-0441013593")] = "Dune";
Console.WriteLine($"Equals, no GetHashCode: found {noHash.ContainsKey(new IsbnNoHash("978-0441013593"))}");

var good = new Dictionary<Isbn, string>();
good[new Isbn("978-0441013593")] = "Dune";
Console.WriteLine($"record key:             found {good.ContainsKey(new Isbn("978-0441013593"))}");

var shelfKey = new Shelf { Room = "A", Number = 1 };
var shelves = new Dictionary<Shelf, string> { [shelfKey] = "Science fiction" };
shelfKey.Number = 2;                                 // the key changes after it was added
Console.WriteLine($"changed key, by itself: found {shelves.ContainsKey(shelfKey)}");
Console.WriteLine($"changed key, old value: found {shelves.ContainsKey(new Shelf { Room = "A", Number = 1 })}");
Console.WriteLine($"but the dictionary still holds {shelves.Count} pair: {string.Join(", ", shelves.Keys)}");

sealed class IsbnNoHash(string digits)               // warning CS0659: Equals without GetHashCode
{
    public string Digits { get; } = digits;
    public override bool Equals(object? obj) => obj is IsbnNoHash other && other.Digits == Digits;
}

record Isbn(string Digits);                          // generated Equals and GetHashCode

record Shelf                                         // a mutable record: a bad key
{
    public required string Room { get; set; }
    public required int Number { get; set; }
}
