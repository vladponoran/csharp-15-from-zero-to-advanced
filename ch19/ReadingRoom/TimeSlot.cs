// An interval of time within one day, kept in minutes since midnight
readonly struct TimeSlot
{
    public int Start { get; }
    public int End { get; }

    public TimeSlot(int start, int end)
    {
        if (start < 0 || end > 24 * 60 || start >= end)
        {
            throw new ArgumentOutOfRangeException(nameof(start), $"Invalid slot: {start}-{end}.");
        }
        Start = start;
        End = end;
    }

    public int Minutes => End - Start;

    public bool Overlaps(TimeSlot other) => Start < other.End && other.Start < End;

    public override string ToString() => $"{Format(Start)}-{Format(End)}";

    // "09:30-11:00"
    public static TimeSlot Parse(string text)
    {
        string[] parts = text.Split('-');
        if (parts.Length != 2)
        {
            throw new FormatException($"'{text}' is not a slot such as 09:30-11:00.");
        }
        return new TimeSlot(ParseTime(parts[0]), ParseTime(parts[1]));
    }

    private static int ParseTime(string text)
    {
        string[] parts = text.Trim().Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes)
            || minutes < 0 || minutes > 59)
        {
            throw new FormatException($"'{text}' is not a time such as 09:30.");
        }
        return hours * 60 + minutes;
    }

    private static string Format(int minutes) => $"{minutes / 60:00}:{minutes % 60:00}";
}
