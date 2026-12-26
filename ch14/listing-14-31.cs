// Listing 14.31: partial properties: a declaration in one part, the implementation in another
Settings settings = new Settings();
settings.Theme = "Dark";
settings.FontSize = 14;
Console.WriteLine($"{settings.Theme}, {settings.FontSize} pt, changes: {settings.Changes}");
settings.FontSize = 14;                             // same value: no change recorded
settings.FontSize = 40;                             // clamped by the implementation
Console.WriteLine($"{settings.Theme}, {settings.FontSize} pt, changes: {settings.Changes}");

// The declaring part: what a tool or a reader needs to know
partial class Settings
{
    public partial string Theme { get; set; }
    public partial int FontSize { get; set; }
    public int Changes { get; private set; }
}

// The implementing part: the accessors with their bodies
partial class Settings
{
    public partial string Theme
    {
        get;
        set
        {
            string theme = value.ToLowerInvariant();
            if (theme != field)
            {
                field = theme;
                Changes++;
            }
        }
    } = "light";

    public partial int FontSize
    {
        get;
        set
        {
            int clamped = Math.Clamp(value, 8, 32);
            if (clamped != field)
            {
                field = clamped;
                Changes++;
            }
        }
    }
}
