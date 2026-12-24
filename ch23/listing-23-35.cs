// Listing 23.35: checked and unchecked extension operators
Count big = new Count(int.MaxValue);
Count one = new Count(1);

Console.WriteLine($"big + one:          {(big + one).Value}");            // the ordinary operator
try
{
    Console.WriteLine($"checked(big + one): {checked(big + one).Value}");
}
catch (OverflowException)
{
    Console.WriteLine("checked(big + one): OverflowException");          // the checked operator
}

// A record from a library: no operators of its own
sealed record Count(int Value);

static class CountOperators
{
    extension(Count)
    {
        public static Count operator +(Count left, Count right) => new Count(left.Value + right.Value);
        public static Count operator checked +(Count left, Count right) =>
            new Count(checked(left.Value + right.Value));
    }
}
