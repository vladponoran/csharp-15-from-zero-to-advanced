// Listing 19.27: how [Flags] changes ToString, Parse and IsDefined
Console.WriteLine($"with [Flags]:    {Days.Monday | Days.Friday}");
Console.WriteLine($"without [Flags]: {PlainDays.Monday | PlainDays.Friday}");
Console.WriteLine($"Weekend: {Days.Saturday | Days.Sunday}, with Monday: {Days.Saturday | Days.Sunday | Days.Monday}");
Console.WriteLine($"an unknown bit: {(Days)128}, with Monday: {(Days)129}");
Console.WriteLine($"~None: {~Days.None}, ~Weekend: {~Days.Weekend}");
Console.WriteLine($"All & ~Weekend: {Days.All & ~Days.Weekend}");

Console.WriteLine($"Parse(\"Monday, Friday\"): {Enum.Parse<Days>("Monday, Friday")}");
Console.WriteLine($"Parse without [Flags]:   {Enum.Parse<PlainDays>("Monday, Friday")}");
Console.WriteLine($"Parse(\"3\"):              {Enum.Parse<Days>("3")}");

Console.WriteLine($"IsDefined(Weekend): {Enum.IsDefined(Days.Weekend)}");
Console.WriteLine($"IsDefined(Monday | Friday): {Enum.IsDefined(Days.Monday | Days.Friday)}");
Console.WriteLine($"F on a plain enum: {PlainDays.Monday | PlainDays.Friday:F}");

Console.WriteLine($"overlapping values: {Overlap.Both}, {Overlap.First | Overlap.Second}");

[Flags]
enum Days
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64,
    Weekend = Saturday | Sunday,
    All = Monday | Tuesday | Wednesday | Thursday | Friday | Saturday | Sunday
}

enum PlainDays
{
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16
}

[Flags]
enum Overlap
{
    First = 1,
    Second = 2,
    Both = 3
}
