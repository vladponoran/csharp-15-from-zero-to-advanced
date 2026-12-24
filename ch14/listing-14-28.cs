// Listing 14.28: rules that involve two properties, and the order of an object initializer
FragileRange a = new FragileRange { Max = 20, Min = 10 };
Console.WriteLine($"Max first: {a.Min}..{a.Max}");

try
{
    FragileRange b = new FragileRange { Min = 10, Max = 20 };   // Min = 10 is checked against Max = 0
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Min first: refused, {e.Message.Split('.')[0]}");
}

Interval c = new Interval(10, 20);                        // both values are checked together
c.SetBounds(30, 40);                                // a method changes both at once
Console.WriteLine($"Interval: {c.Min}..{c.Max}, length {c.Length}");
try
{
    c.SetBounds(50, 45);
}
catch (ArgumentException e)
{
    Console.WriteLine($"SetBounds(50, 45): refused, still {c.Min}..{c.Max} ({e.Message})");
}

class FragileRange                                  // validates each property against the other
{
    public int Min
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, Max);
            field = value;
        }
    }

    public int Max
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, Min);
            field = value;
        }
    }
}

class Interval
{
    public Interval(int min, int max)
    {
        SetBounds(min, max);
    }

    public int Min { get; private set; }
    public int Max { get; private set; }
    public int Length => Max - Min;

    public void SetBounds(int min, int max)
    {
        if (min > max)
        {
            throw new ArgumentException($"min {min} is greater than max {max}.");
        }
        Min = min;
        Max = max;
    }
}
