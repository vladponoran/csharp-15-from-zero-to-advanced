// Challenge 18: a pipeline of text filters
string[] specs = ["trim", "collapse", "replace:colour=color", "upper", "truncate:24"];
ITextFilter pipeline = new Pipeline(specs);

Console.WriteLine(((IDescribed)pipeline).Describe());
string[] samples = ["  the   colour of   the sea  ", "colour", "   ", "a colour   description that is far too long"];
foreach (string sample in samples)
{
    Console.WriteLine($"\"{sample}\" -> \"{pipeline.Apply(sample)}\"");
}

string[] wrong = ["reverse", "truncate:-3", "replace:nothing"];
foreach (string spec in wrong)
{
    try
    {
        ITextFilter.Create(spec);
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"{spec}: {e.Message}");
    }
}

interface ITextFilter
{
    string Name { get; }
    string Apply(string text);

    bool SkipsEmptyText => true;                // by default, empty text passes through unchanged

    sealed string Run(string text) => SkipsEmptyText && text.Trim().Length == 0 ? text : Apply(text);

    static ITextFilter Create(string spec)
    {
        string[] parts = spec.Split(':', 2);
        string argument = parts.Length == 2 ? parts[1] : "";
        return parts[0] switch
        {
            "trim" => new TrimFilter(),
            "collapse" => new CollapseFilter(),
            "upper" => new UpperFilter(),
            "replace" => ReplaceFilter.Parse(argument),
            "truncate" => int.TryParse(argument, out int length) && length > 0
                ? new TruncateFilter(length)
                : throw new ArgumentException($"'{argument}' is not a positive length."),
            _ => throw new ArgumentException($"Unknown filter '{parts[0]}'."),
        };
    }
}

interface IDescribed
{
    string Describe();
}

class TrimFilter : ITextFilter
{
    public string Name => "trim";
    public string Apply(string text) => text.Trim();
    public bool SkipsEmptyText => false;        // trimming "   " is useful: it gives ""
}

class CollapseFilter : ITextFilter
{
    public string Name => "collapse";

    public string Apply(string text)
    {
        string result = text;
        while (result.Contains("  "))
        {
            result = result.Replace("  ", " ");
        }
        return result;
    }
}

class UpperFilter : ITextFilter
{
    public string Name => "upper";
    public string Apply(string text) => text.ToUpperInvariant();
}

class ReplaceFilter(string oldText, string newText) : ITextFilter
{
    public string Name => $"replace '{oldText}' with '{newText}'";
    public string Apply(string text) => text.Replace(oldText, newText);

    public static ReplaceFilter Parse(string argument)
    {
        string[] pair = argument.Split('=');
        if (pair.Length != 2 || pair[0].Length == 0)
        {
            throw new ArgumentException($"'{argument}' is not of the form old=new.");
        }
        return new ReplaceFilter(pair[0], pair[1]);
    }
}

class TruncateFilter(int length) : ITextFilter
{
    public string Name => $"truncate to {length}";
    public string Apply(string text) => text.Length <= length ? text : text[..(length - 1)] + "…";
}

class Pipeline : ITextFilter, IDescribed        // a filter made of filters
{
    private readonly ITextFilter[] filters;

    public Pipeline(string[] specs)
    {
        filters = new ITextFilter[specs.Length];
        for (int i = 0; i < specs.Length; i++)
        {
            filters[i] = ITextFilter.Create(specs[i]);
        }
    }

    public string Name => $"pipeline of {filters.Length}";

    public string Apply(string text)
    {
        foreach (ITextFilter filter in filters)
        {
            text = filter.Run(text);
        }
        return text;
    }

    bool ITextFilter.SkipsEmptyText => false;

    string IDescribed.Describe()
    {
        string description = Name + ":";
        foreach (ITextFilter filter in filters)
        {
            description += $" [{filter.Name}]";
        }
        return description;
    }
}
