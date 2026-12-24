// Exercise 30.3: a text pipeline built at run time from a description, with factories of functions
string[] recipes = ["trim|upper", "trim|words|repeat:2", "reverse|lower", "trim|shout:3", "trim|unknown"];
string input = "  the left hand  ";
foreach (string recipe in recipes)
{
    Console.WriteLine($"{recipe,-22}{Run(recipe, input)}");
}

static string Run(string recipe, string input)
{
    try
    {
        return $" -> [{Pipeline.Build(recipe)(input)}]";
    }
    catch (ArgumentException ex)
    {
        return $" -> error: {ex.Message}";
    }
}

static class Pipeline
{
    // Each factory receives the step's argument (or null) and returns the function for that step.
    private static readonly Dictionary<string, Func<string?, Func<string, string>>> factories = new()
    {
        ["trim"] = _ => static s => s.Trim(),
        ["upper"] = _ => static s => s.ToUpperInvariant(),
        ["lower"] = _ => static s => s.ToLowerInvariant(),
        ["reverse"] = _ => static s =>
        {
            char[] letters = s.ToCharArray();
            Array.Reverse(letters);
            return new string(letters);
        },
        ["words"] = _ => static s => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries)),
        ["repeat"] = arg =>
        {
            int times = int.Parse(arg ?? "2");
            return s => string.Join(" ", Repeat(s, times));        // captures times
        },
        ["shout"] = arg =>
        {
            string marks = new('!', int.Parse(arg ?? "1"));
            return s => s.ToUpperInvariant() + marks;              // captures marks
        },
    };

    public static Func<string, string> Build(string recipe)
    {
        Func<string, string> result = static s => s;
        foreach (string step in recipe.Split('|'))
        {
            string[] parts = step.Split(':', 2);
            if (!factories.TryGetValue(parts[0], out var factory))
            {
                throw new ArgumentException($"unknown step '{parts[0]}'", nameof(recipe));
            }
            Func<string, string> previous = result, next = factory(parts.Length > 1 ? parts[1] : null);
            result = s => next(previous(s));                       // compose: previous first, then next
        }
        return result;
    }

    private static IEnumerable<string> Repeat(string s, int times)
    {
        for (int i = 0; i < times; i++)
        {
            yield return s;
        }
    }
}
