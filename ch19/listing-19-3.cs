// Listing 19.3: constructors, field initializers and default values
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Reading declared = new Reading();             // runs the parameterless constructor
Reading zeroed = default;                     // all bits zero, no constructor
Reading[] array = new Reading[2];             // elements are zero, no constructor
Reading full = new Reading("lab", 21.5);
Console.WriteLine($"new Reading():  {declared.Sensor}, {declared.Value}");
Console.WriteLine($"default:        {zeroed.Sensor is null}, {zeroed.Value}");
Console.WriteLine($"array[0]:       {array[0].Sensor is null}, {array[0].Value}");
Console.WriteLine($"with arguments: {full.Sensor}, {full.Value}");

Settings plain = new Settings();              // no parameterless constructor declared
Settings custom = new Settings(5);
Console.WriteLine($"new Settings():  retries {plain.Retries}, timeout {plain.Timeout}, name {plain.Name ?? "(null)"}");
Console.WriteLine($"new Settings(5): retries {custom.Retries}, timeout {custom.Timeout}, name {custom.Name}");

Counter counter = new Counter(10);
counter.Step();
counter.Step();
Console.WriteLine($"counter: start {counter.Start}, current {counter.Current}, steps {counter.Steps}");
counter.Reset();
Console.WriteLine($"after Reset: start {counter.Start}, current {counter.Current}, steps {counter.Steps}");

Ticket ticket = new Ticket { Holder = "Ana" };   // required: the initializer must set Holder
Ticket blank = default;                          // ... but default bypasses the rule
Console.WriteLine($"ticket: {ticket.Holder}, default: {blank.Holder is null}");

struct Reading
{
    public string Sensor;
    public double Value;

    public Reading()
    {
        Sensor = "unknown";
        Value = double.NaN;
    }

    public Reading(string sensor, double value)
    {
        Sensor = sensor;
        Value = value;
    }
}

struct Settings
{
    public int Retries = 3;
    public int Timeout = 30;
    public string? Name;

    public Settings(int retries)
    {
        Retries = retries;                    // Timeout keeps its initializer
        Name = "custom";
    }
}

struct Ticket
{
    public required string Holder { get; init; }
}

struct Counter
{
    public int Start;
    public int Current;
    public int Steps;

    public Counter(int start)
    {
        Console.WriteLine($"in the constructor: Steps = {Steps}");
        Start = start;                        // Steps is never assigned:
        Current = start;                      // it is zero (C# 11 and later)
    }

    public void Step()
    {
        Current++;
        Steps++;
    }

    public void Reset()
    {
        this = new Counter(Start);            // replaces the whole value
    }
}
