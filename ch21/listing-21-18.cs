// Listing 21.18: equality and comparison operators, consistent with Equals and CompareTo
CallNumber a = new CallNumber("QA", 76);
CallNumber b = new CallNumber("qa", 76);
CallNumber c = new CallNumber("QA", 9);
CallNumber? none = null;

Console.WriteLine($"a == b: {a == b}, a != b: {a != b}, a.Equals(b): {a.Equals(b)}");
Console.WriteLine($"a == c: {a == c}, a > c: {a > c}, c <= a: {c <= a}, a >= b: {a >= b}");
Console.WriteLine($"a == null: {a == null}, null == a: {null == a}, none == null: {none == null}");
Console.WriteLine($"a is null: {a is null}, a > null: {a > null}, null < a: {null < a}");
Console.WriteLine($"(object?)a == b: {(object?)a == b}   (object's ==: references)");
Console.WriteLine($"operator calls: {CallNumber.OperatorCalls}");

sealed class CallNumber : IEquatable<CallNumber>, IComparable<CallNumber>
{
    public static int OperatorCalls;

    public CallNumber(string letters, int number)
    {
        Letters = letters.ToUpperInvariant();
        Number = number;
    }

    public string Letters { get; }
    public int Number { get; }

    public bool Equals(CallNumber? other) =>
        other is not null && Letters == other.Letters && Number == other.Number;
    public override bool Equals(object? obj) => Equals(obj as CallNumber);
    public override int GetHashCode() => HashCode.Combine(Letters, Number);

    public int CompareTo(CallNumber? other)
    {
        if (other is null) return 1;
        int result = string.CompareOrdinal(Letters, other.Letters);
        return result != 0 ? result : Number.CompareTo(other.Number);
    }

    public static bool operator ==(CallNumber? left, CallNumber? right)
    {
        OperatorCalls++;
        if (left is null) return right is null;      // not left == null: that would call this operator again
        return left.Equals(right);
    }
    public static bool operator !=(CallNumber? left, CallNumber? right) => !(left == right);

    public static bool operator <(CallNumber? left, CallNumber? right) => Compare(left, right) < 0;
    public static bool operator >(CallNumber? left, CallNumber? right) => Compare(left, right) > 0;
    public static bool operator <=(CallNumber? left, CallNumber? right) => Compare(left, right) <= 0;
    public static bool operator >=(CallNumber? left, CallNumber? right) => Compare(left, right) >= 0;

    private static int Compare(CallNumber? left, CallNumber? right)
    {
        if (left is null) return right is null ? 0 : -1;
        return left.CompareTo(right);
    }

    public override string ToString() => $"{Letters}{Number}";
}
