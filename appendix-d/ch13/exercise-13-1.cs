// Exercise 13.1 (solution): a thermostat that keeps its target in range
Thermostat living = new Thermostat("living room", 21);
Thermostat bedroom = new Thermostat("bedroom", 18);
living.Raise(3);
bedroom.Lower(2);
Console.WriteLine(living.Describe());
Console.WriteLine(bedroom.Describe());
living.Raise(10);                                   // clamped to the maximum
bedroom.Lower(10);                                  // clamped to the minimum
Console.WriteLine(living.Describe());
Console.WriteLine(bedroom.Describe());
try
{
    new Thermostat("garage", 40);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name} for '{e.ParamName}'");
}

class Thermostat
{
    private readonly string room;
    private readonly int minimum = 12;
    private readonly int maximum = 28;
    private int target;
    private int changes;

    public Thermostat(string room, int target)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(target, minimum);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(target, maximum);
        this.room = room;
        this.target = target;
    }

    public void Raise(int degrees) => SetTarget(target + degrees);

    public void Lower(int degrees) => SetTarget(target - degrees);

    private void SetTarget(int value)
    {
        target = Math.Clamp(value, minimum, maximum);
        changes++;
    }

    public string Describe() => $"{room}: {target} °C (range {minimum}-{maximum}, {changes} change(s))";
}
