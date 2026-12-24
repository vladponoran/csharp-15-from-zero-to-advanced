// Listing 29.25: passing state as an argument instead of capturing it
string[] titles = ["Dune", "Emma", "Walden", "Middlemarch", "Persuasion"];
int minimum = 5;

// Capturing: a closure and a delegate for every call of the method that contains the lambda.
int longTitles = Counting.Count(titles, t => t.Length > minimum);

// State-passing: the state travels as an argument, so the lambda can be static.
int longTitles2 = Counting.Count(titles, static (t, min) => t.Length > min, minimum);
Console.WriteLine($"capturing: {longTitles}, state-passing: {longTitles2}");

// .NET uses the same technique. string.Create builds a string in place, with a state argument:
string initials = string.Create(titles.Length, titles, static (span, source) =>
{
    for (int i = 0; i < span.Length; i++)
    {
        span[i] = source[i][0];                      // the first letter of each title
    }
});
Console.WriteLine($"initials: {initials}");

static class Counting
{
    public static int Count<T>(T[] items, Func<T, bool> condition)
    {
        int count = 0;
        foreach (T item in items)
        {
            if (condition(item))
            {
                count++;
            }
        }
        return count;
    }

    public static int Count<T, TState>(T[] items, Func<T, TState, bool> condition, TState state)
    {
        int count = 0;
        foreach (T item in items)
        {
            if (condition(item, state))
            {
                count++;
            }
        }
        return count;
    }
}
