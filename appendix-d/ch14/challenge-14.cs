// Challenge: preferences that remember their changes
Preferences prefs = new Preferences { UserName = "ana" };
prefs.Theme = "dark";
prefs.FontSize = 16;
prefs.FontSize = 16;                                // no change: not recorded
prefs.Language = "ro";
prefs.FontSize = 99;                                // clamped to 32
Console.WriteLine(prefs.Describe());
Console.WriteLine($"changes: {prefs.ChangeCount}, has changes: {prefs.HasChanges}");
foreach (string entry in prefs.History)
{
    Console.WriteLine($"  {entry}");
}

string[] copy = prefs.History;
copy[0] = "tampered";
Console.WriteLine($"history is protected: {prefs.History[0]}");

prefs.Reset();
Console.WriteLine(prefs.Describe());
Console.WriteLine($"after reset: {prefs.ChangeCount} change(s), last: {prefs.History[^1]}");

try
{
    prefs.Language = "xx-long";
}
catch (ArgumentException e)
{
    Console.WriteLine($"refused: {e.Message}");
}

class Preferences
{
    private string[] history = new string[4];

    public required string UserName { get; init; }

    public string Theme
    {
        get;
        set
        {
            string theme = value.Trim().ToLowerInvariant();
            if (theme != field)
            {
                Record(nameof(Theme), field, theme);
                field = theme;
            }
        }
    } = "light";

    public int FontSize
    {
        get;
        set
        {
            int size = Math.Clamp(value, 8, 32);
            if (size != field)
            {
                Record(nameof(FontSize), field.ToString(), size.ToString());
                field = size;
            }
        }
    } = 12;

    public string Language
    {
        get;
        set
        {
            if (value.Length != 2)
            {
                throw new ArgumentException($"'{value}' is not a two-letter language code.", nameof(value));
            }
            if (value != field)
            {
                Record(nameof(Language), field, value);
                field = value;
            }
        }
    } = "en";

    public int ChangeCount { get; private set; }
    public bool HasChanges => ChangeCount > 0;
    public string[] History => history[..ChangeCount];

    public void Reset()
    {
        Theme = "light";
        FontSize = 12;
        Language = "en";
    }

    public string Describe() => $"{UserName}: theme {Theme}, font {FontSize} pt, language {Language}";

    private void Record(string property, string oldValue, string newValue)
    {
        if (ChangeCount == history.Length)
        {
            Array.Resize(ref history, history.Length * 2);
        }
        history[ChangeCount] = $"{ChangeCount + 1}. {property}: {oldValue} -> {newValue}";
        ChangeCount++;
    }
}
