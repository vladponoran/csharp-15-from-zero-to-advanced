// Listing 21.31: ^ and .. on your own type, and an indexer that returns a reference
Playlist list = new Playlist(["Intro", "Dune", "Emma", "Ulysses", "Outro"]);

Console.WriteLine($"list[^1] = {list[^1]}, list[^2] = {list[^2]}");       // Length + this[int]
Playlist middle = list[1..^1];                                           // Length + Slice(int, int)
Console.WriteLine($"list[1..^1] = {middle}");
Console.WriteLine($"list[..2] = {list[..2]}, list[3..] = {list[3..]}");

Counters counters = new Counters(3);
counters[0].Add(5);                     // changes the struct inside the array, not a copy
counters[^1].Add(2);
ref Counter first = ref counters[0];
first.Add(1);
Console.WriteLine($"counters: {counters[0].Total} {counters[1].Total} {counters[2].Total}");

Copies copies = new Copies(3);
copies[0].Add(5);                       // changes a copy, which is then lost
Console.WriteLine($"copies[0].Total = {copies[0].Total}");

class Playlist(string[] titles)
{
    public int Length => titles.Length;

    public string this[int index] => titles[index];

    public Playlist Slice(int start, int length) => new Playlist(titles[start..(start + length)]);

    public override string ToString() => "[" + string.Join(", ", titles) + "]";
}

struct Counter
{
    public int Total { get; private set; }
    public void Add(int amount) => Total += amount;
}

class Counters(int count)
{
    private readonly Counter[] items = new Counter[count];

    public int Length => items.Length;

    public ref Counter this[int index] => ref items[index];
}

class Copies(int count)
{
    private readonly Counter[] items = new Counter[count];

    public Counter this[int index] => items[index];       // returns a copy
}
