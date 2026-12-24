// CallNumber.cs: a shelf mark that sorts the way a librarian expects
sealed class CallNumber : IEquatable<CallNumber>, IComparable<CallNumber>
{
    private CallNumber(string letters, int number, string cutter)
    {
        Letters = letters;
        Number = number;
        Cutter = cutter;
    }

    public string Letters { get; }   // the subject class, such as QA
    public int Number { get; }       // the number within the class, such as 76
    public string Cutter { get; }    // the author mark, such as H47

    // "QA76 H47": letters, a number, a space, an author mark
    public static explicit operator CallNumber(string text)
    {
        string[] parts = text.Trim().ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2) throw new FormatException($"'{text}' is not a call number.");
        int digits = 0;
        while (digits < parts[0].Length && char.IsLetter(parts[0][digits])) digits++;
        if (digits == 0 || !int.TryParse(parts[0][digits..], out int number))
            throw new FormatException($"'{text}' is not a call number.");
        return new CallNumber(parts[0][..digits], number, parts[1]);
    }

    public bool Equals(CallNumber? other) =>
        other is not null && Letters == other.Letters && Number == other.Number && Cutter == other.Cutter;
    public override bool Equals(object? obj) => Equals(obj as CallNumber);
    public override int GetHashCode() => HashCode.Combine(Letters, Number, Cutter);

    // letters in ordinal order, then numbers as numbers (QA9 before QA76), then the author mark
    public int CompareTo(CallNumber? other)
    {
        if (other is null) return 1;
        int result = string.CompareOrdinal(Letters, other.Letters);
        if (result == 0) result = Number.CompareTo(other.Number);
        if (result == 0) result = string.CompareOrdinal(Cutter, other.Cutter);
        return result;
    }

    public static bool operator ==(CallNumber? left, CallNumber? right) =>
        left is null ? right is null : left.Equals(right);
    public static bool operator !=(CallNumber? left, CallNumber? right) => !(left == right);
    public static bool operator <(CallNumber? left, CallNumber? right) => Compare(left, right) < 0;
    public static bool operator >(CallNumber? left, CallNumber? right) => Compare(left, right) > 0;
    public static bool operator <=(CallNumber? left, CallNumber? right) => Compare(left, right) <= 0;
    public static bool operator >=(CallNumber? left, CallNumber? right) => Compare(left, right) >= 0;

    private static int Compare(CallNumber? left, CallNumber? right) =>
        left is null ? (right is null ? 0 : -1) : left.CompareTo(right);

    public override string ToString() => $"{Letters}{Number} {Cutter}";
}
