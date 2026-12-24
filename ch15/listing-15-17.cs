// Listing 15.17: static initializers run in textual order; a forward reference reads a default value
Console.WriteLine($"Limits: Total = {Limits.Total}, PerDay = {Limits.PerDay}, Days = {Limits.Days}");
Console.WriteLine($"Fixed:  Total = {Fixed.Total}, PerDay = {Fixed.PerDay}, Days = {Fixed.Days}");
Console.WriteLine();
Console.WriteLine($"Ping.Value = {Ping.Value}");
Console.WriteLine($"Pong.Value = {Pong.Value}");

static class Limits
{
    public static readonly int Total = PerDay * Days;   // runs first: PerDay and Days are still 0
    public static readonly int PerDay = 8;
    public static readonly int Days = 5;
}

static class Fixed
{
    public static readonly int PerDay = 8;
    public static readonly int Days = 5;
    public static readonly int Total = PerDay * Days;   // runs last: 40
}

static class Ping
{
    public static readonly int Value = Pong.Value + 1;  // needs Pong, which needs Ping...
}

static class Pong
{
    public static readonly int Value = Ping.Value + 10; // ...which is in the middle of its own initialization
}
