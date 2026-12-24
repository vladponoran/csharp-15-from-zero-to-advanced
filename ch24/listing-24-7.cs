// Listing 24.7: several type parameters, and types that differ only in arity
var loan = new Pair<string, DateOnly>("Dune", new DateOnly(2027, 1, 6));
var score = new Pair<string, int>("Emma", 5);
Console.WriteLine($"{loan.First} is due on {loan.Second:yyyy-MM-dd}");
Console.WriteLine($"{score.First} has {score.Second} stars");
Console.WriteLine(score.Swap().First + 1);         // Swap returns a Pair<int, string>

var empty = new Box();
var one = new Box<string>("Walden");
var two = new Box<string, int>("Walden", 1854);
Console.WriteLine($"{empty.Describe()} | {one.Describe()} | {two.Describe()}");

class Pair<TFirst, TSecond>
{
    public Pair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }

    public TFirst First { get; }
    public TSecond Second { get; }

    public Pair<TSecond, TFirst> Swap() => new(Second, First);
}

class Box
{
    public string Describe() => "an empty box";
}

class Box<T>
{
    private readonly T content;
    public Box(T content) => this.content = content;
    public string Describe() => $"a box with {content}";
}

class Box<T1, T2>
{
    private readonly T1 first;
    private readonly T2 second;
    public Box(T1 first, T2 second) => (this.first, this.second) = (first, second);
    public string Describe() => $"a box with {first} and {second}";
}
