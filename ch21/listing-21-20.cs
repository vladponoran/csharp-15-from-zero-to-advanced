// Listing 21.20: checked and unchecked versions of an operator
Count big = new Count(int.MaxValue);
Count one = new Count(1);

Console.WriteLine($"default context: {big + one}");
Console.WriteLine($"unchecked:       {unchecked(big + one)}");
try
{
    Console.WriteLine($"checked:         {checked(big + one)}");
}
catch (OverflowException e)
{
    Console.WriteLine($"checked:         {e.GetType().Name}: {e.Message}");
}
Console.WriteLine($"checked, with *: {checked(big * 1)}   (no checked *, so the regular one runs)");

readonly struct Count(int value)
{
    public int Value { get; } = value;

    public static Count operator +(Count a, Count b) => new Count(unchecked(a.Value + b.Value));
    public static Count operator checked +(Count a, Count b) => new Count(checked(a.Value + b.Value));
    public static Count operator *(Count a, int factor) => new Count(unchecked(a.Value * factor));

    public override string ToString() => Value.ToString();
}
