// Listing 35.4: list patterns combined with other patterns, on unions and on words
Book[] books =
[
    new("Good Omens", ["Pratchett", "Gaiman"], 412),
    new("Dune", ["Herbert"], 412),
    new("The Talisman", ["King", "Straub"], 921),
    new("Anthology", [], 300),
];

// Inside a property pattern: the list of authors, by position
foreach (Book book in books)
{
    string credit = book switch
    {
        { Authors: [] } => "no author",
        { Authors: [var single] } => $"by {single}",
        { Authors: [var first, var second] } => $"by {first} and {second}",
        { Authors: [var first, ..] } => $"by {first} and others",
    };
    Console.WriteLine($"{book.Title,-13} {credit}");
}

// Element patterns that are property patterns: the first book is long, the last has one author
Console.WriteLine($"starts with a long book: {books is [{ Pages: > 900 }, ..]}");
Console.WriteLine($"a long book third: {books is [_, _, { Pages: > 900 }, ..]}");
Console.WriteLine($"ends with an anthology: {books is [.., { Authors: [] }]}");

// On a union, a list pattern needs the case type first: the union itself is not a list
Batch[] batches = [new int[] { 4, 8, 15 }, new int[0], "abc", default];
foreach (Batch batch in batches)
{
    string description = batch switch
    {
        int[] and [] => "no numbers",
        int[] and [var first, .., var last] => $"numbers from {first} to {last}",
        int[] and [var only] => $"just {only}",
        string and [var letter, ..] => $"text starting with '{letter}'",
        string => "empty text",
        null => "nothing",
    };
    Console.WriteLine(description);
}

// Words of a command line: each arm is the shape of one command
string[] lines = ["lend 978-0441013593 to 7", "return 978-0441013593", "renew", "find dune messiah", "lend dune", ""];
foreach (string line in lines)
{
    string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string meaning = words switch
    {
        ["lend", var isbn, "to", var member] => $"lend {isbn} to member {member}",
        ["return", var isbn] => $"return {isbn}",
        ["find", .. var terms] and [_, _, ..] => $"search for {terms.Length} words: {string.Join("+", terms)}",
        [var verb, ..] => $"cannot understand '{verb}' followed by {words.Length - 1} word(s)",
        [] => "empty line",
    };
    Console.WriteLine($"{line,-26} -> {meaning}");
}

record Book(string Title, string[] Authors, int Pages);
union Batch(int[], string);
