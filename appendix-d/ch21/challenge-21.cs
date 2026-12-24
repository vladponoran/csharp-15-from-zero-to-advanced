// Challenge: BigNatural, a natural number of any size
BigNatural factorial = 1;                       // implicit from ulong
for (uint i = 2; i <= 30; i++) factorial *= i;  // static * and the implicit conversion of i
Console.WriteLine($"30! = {factorial} ({factorial.Length} digits)");
Console.WriteLine($"digit 0 = {factorial[0]}, digit 7 = {factorial[7]}, digit 99 = {factorial[99]}");

BigNatural max = ulong.MaxValue;
BigNatural beyond = max + 1;
Console.WriteLine($"ulong.MaxValue + 1 = {beyond}");
Console.WriteLine($"(ulong)max = {(ulong)max}, unchecked((ulong)beyond) = {unchecked((ulong)beyond)}");
try
{
    ulong overflow = checked((ulong)beyond);
}
catch (OverflowException e)
{
    Console.WriteLine($"checked((ulong)beyond): {e.Message}");
}

BigNatural a = (BigNatural)"123456789012345678901234567890";
BigNatural b = (BigNatural)"000123456789012345678901234567890";
Console.WriteLine($"a == b: {a == b}, same hash: {a.GetHashCode() == b.GetHashCode()}, a < beyond: {a < beyond}, a > beyond: {a > beyond}");

BigNatural[] numbers = [factorial, 7, beyond, 0, a];
Array.Sort(numbers);
Console.WriteLine($"sorted: {string.Join(", ", numbers)}");

try
{
    BigNatural bad = (BigNatural)"12a4";
}
catch (FormatException e)
{
    Console.WriteLine(e.Message);
}

readonly struct BigNatural : IEquatable<BigNatural>, IComparable<BigNatural>
{
    private readonly byte[]? digits;   // least significant first, no leading zeros; null means 0

    private BigNatural(byte[] digits) => this.digits = Trim(digits);

    private byte[] Digits => digits ?? [0];
    public int Length => Digits.Length;

    public int this[int position] =>
        position >= 0 && position < Length ? Digits[position] : 0;

    private static byte[] Trim(byte[] value)
    {
        int length = value.Length;
        while (length > 1 && value[length - 1] == 0) length--;
        return length == value.Length ? value : value[..length];
    }

    public static implicit operator BigNatural(ulong value)
    {
        byte[] result = [];
        do
        {
            result = [.. result, (byte)(value % 10)];
            value /= 10;
        } while (value != 0);
        return new BigNatural(result);
    }

    public static explicit operator BigNatural(string text)
    {
        if (text.Length == 0) throw new FormatException("An empty string is not a number.");
        byte[] result = new byte[text.Length];
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[text.Length - 1 - i];
            if (c < '0' || c > '9') throw new FormatException($"'{text}' is not a natural number.");
            result[i] = (byte)(c - '0');
        }
        return new BigNatural(result);
    }

    public static explicit operator ulong(BigNatural n)
    {
        ulong result = 0;
        for (int i = n.Length - 1; i >= 0; i--) result = unchecked(result * 10 + (ulong)n[i]);
        return result;
    }

    public static explicit operator checked ulong(BigNatural n)
    {
        ulong result = 0;
        for (int i = n.Length - 1; i >= 0; i--) result = checked(result * 10 + (ulong)n[i]);
        return result;
    }

    public static BigNatural operator +(BigNatural x, BigNatural y)
    {
        int length = Math.Max(x.Length, y.Length) + 1;
        byte[] result = new byte[length];
        int carry = 0;
        for (int i = 0; i < length; i++)
        {
            int sum = x[i] + y[i] + carry;
            result[i] = (byte)(sum % 10);
            carry = sum / 10;
        }
        return new BigNatural(result);
    }

    public static BigNatural operator *(BigNatural x, BigNatural y)
    {
        int[] work = new int[x.Length + y.Length];
        for (int i = 0; i < x.Length; i++)
            for (int j = 0; j < y.Length; j++)
                work[i + j] += x[i] * y[j];
        byte[] result = new byte[work.Length];
        int carry = 0;
        for (int k = 0; k < work.Length; k++)
        {
            int value = work[k] + carry;
            result[k] = (byte)(value % 10);
            carry = value / 10;
        }
        return new BigNatural(result);
    }

    public bool Equals(BigNatural other) => CompareTo(other) == 0;

    public override bool Equals(object? obj) => obj is BigNatural other && Equals(other);

    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        foreach (byte d in Digits) hash.Add(d);
        return hash.ToHashCode();
    }

    public int CompareTo(BigNatural other)
    {
        if (Length != other.Length) return Length.CompareTo(other.Length);
        for (int i = Length - 1; i >= 0; i--)
            if (this[i] != other[i]) return this[i].CompareTo(other[i]);
        return 0;
    }

    public static bool operator ==(BigNatural x, BigNatural y) => x.Equals(y);
    public static bool operator !=(BigNatural x, BigNatural y) => !x.Equals(y);
    public static bool operator <(BigNatural x, BigNatural y) => x.CompareTo(y) < 0;
    public static bool operator >(BigNatural x, BigNatural y) => x.CompareTo(y) > 0;
    public static bool operator <=(BigNatural x, BigNatural y) => x.CompareTo(y) <= 0;
    public static bool operator >=(BigNatural x, BigNatural y) => x.CompareTo(y) >= 0;

    public override string ToString()
    {
        char[] text = new char[Length];
        for (int i = 0; i < Length; i++) text[Length - 1 - i] = (char)('0' + Digits[i]);
        return new string(text);
    }
}
