// Exercise 13.3 (solution): a clock with chained constructors
Clock midnight = new Clock();
Clock nine = new Clock(9);
Clock lunch = new Clock(12, 30);
Console.WriteLine($"{midnight.Format()} {nine.Format()} {lunch.Format()}");

lunch.AddMinutes(45);
Console.WriteLine($"lunch + 45 min: {lunch.Format()}");
nine.AddMinutes(-600);
Console.WriteLine($"nine - 600 min: {nine.Format()}");
midnight.AddMinutes(24 * 60 * 3 + 1);
Console.WriteLine($"midnight + 3 days and 1 min: {midnight.Format()}");

try
{
    new Clock(24, 0);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name} for '{e.ParamName}'");
}

class Clock
{
    private int minutes;                            // minutes since midnight, 0 to 1439

    public Clock(int hours, int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(hours);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hours, 23);
        ArgumentOutOfRangeException.ThrowIfNegative(minutes);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minutes, 59);
        this.minutes = hours * 60 + minutes;
    }

    public Clock(int hours) : this(hours, 0)
    {
    }

    public Clock() : this(0)
    {
    }

    public void AddMinutes(int delta)
    {
        int day = 24 * 60;
        minutes = ((minutes + delta) % day + day) % day;   // also correct for negative deltas
    }

    public string Format() => $"{minutes / 60:D2}:{minutes % 60:D2}";
}
