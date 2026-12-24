// Listing 14.6: compound operators on properties: +=, ??= and the null-conditional forms
Holder holder = new Holder();
holder.Inner.Count += 1;                            // Inner is read once, Count read and written
Console.WriteLine("--");

Counter counter = new Counter();
counter.Label ??= "first";                          // Label is null: get, then set
counter.Label ??= "second";                         // Label is set: get only
Console.WriteLine($"label: {counter.Label}");
Console.WriteLine("--");

Counter? missing = null;
missing?.Count += 5;                                // C# 14: nothing is evaluated when missing is null
Counter? present = new Counter();
present?.Count += 5;                                // get and set, through ?.
Console.WriteLine($"present: {present?.Count}");

class Holder
{
    private readonly Counter inner = new Counter();

    public Counter Inner
    {
        get
        {
            Console.WriteLine("  get Inner");
            return inner;
        }
    }
}

class Counter
{
    private int count;
    private string? label;

    public int Count
    {
        get
        {
            Console.WriteLine("  get Count");
            return count;
        }
        set
        {
            Console.WriteLine($"  set Count = {value}");
            count = value;
        }
    }

    public string? Label
    {
        get
        {
            Console.WriteLine("  get Label");
            return label;
        }
        set
        {
            Console.WriteLine($"  set Label = {value}");
            label = value;
        }
    }
}
