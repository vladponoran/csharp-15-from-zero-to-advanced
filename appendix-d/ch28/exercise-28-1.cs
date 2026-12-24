// Exercise 28.1: a range of numbers with a step, checked eagerly and safe at the edges
Print("1815..1830 step 5", Sequences.Between(1815, 1830, 5));
Print("10..1 step -3     ", Sequences.Between(10, 1, -3));
Print("1..10 step -1     ", Sequences.Between(1, 10, -1));
Print("near int.MaxValue ", Sequences.Between(int.MaxValue - 4, int.MaxValue, 2));
Print("near int.MinValue ", Sequences.Between(int.MinValue + 3, int.MinValue, -2));
try
{
    IEnumerable<int> never = Sequences.Between(1, 10, 0);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"step 0: {e.ParamName} rejected in the call");
}

static void Print(string label, IEnumerable<int> values) =>
    Console.WriteLine($"{label} {string.Join(" ", values)}");

static class Sequences
{
    public static IEnumerable<int> Between(int from, int to, int step)
    {
        if (step == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(step), "the step cannot be 0");
        }
        return Walk(from, to, step);

        static IEnumerable<int> Walk(int from, int to, int step)
        {
            if (step > 0 ? from > to : from < to)
            {
                yield break;                                  // the range runs the other way: empty
            }
            long value = from;                                // long: value + step cannot overflow
            while (step > 0 ? value <= to : value >= to)
            {
                yield return (int)value;
                value += step;
            }
        }
    }
}
