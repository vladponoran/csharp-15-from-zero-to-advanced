// Listing 19.5: a struct with a primary constructor
Interval morning = new Interval(9, 12);
Interval copy = morning;
copy.Shift(2);                                  // changes the copy's captured parameters
Console.WriteLine($"morning: {morning.Describe()}, length {morning.Length}");
Console.WriteLine($"copy:    {copy.Describe()}, length {copy.Length}");

Interval empty = new Interval();                // still possible: start and end are 0
Interval fromDefault = default;
Console.WriteLine($"new Interval(): {empty.Describe()}, default: {fromDefault.Describe()}");

Tag tag = new Tag("urgent");
Console.WriteLine($"{tag.Text} ({tag.Length} characters)");

struct Interval(int start, int end)
{
    public int Length => end - start;           // uses the parameters directly

    public void Shift(int hours)
    {
        start += hours;                         // allowed: the struct is not readonly
        end += hours;
    }

    public string Describe() => $"{start}:00-{end}:00";
}

struct Tag(string text)
{
    public string Text { get; } = text;         // only initializes a property
    public int Length { get; } = text.Length;
}
