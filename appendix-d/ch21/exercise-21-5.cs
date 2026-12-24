// Exercise 21.5: a Polynomial with an indexer, static operators and a C# 14 compound operator
Polynomial p = new Polynomial();
p[2] = 3;                       // 3x^2
p[0] = -1;                      // - 1
p[1] = 2;                       // + 2x
Console.WriteLine($"p(x) = {p}, degree {p.Degree}, p(2) = {p.Evaluate(2)}");

Polynomial q = new Polynomial { [1] = 1, [0] = 1 };   // x + 1
Console.WriteLine($"q(x) = {q}");
Console.WriteLine($"p + q = {p + q}");
Console.WriteLine($"p * q = {p * q}");
Console.WriteLine($"p[10] = {p[10]}   (missing coefficients are 0)");

Polynomial alias = p;
p += q;                         // instance +=: p changes in place, so the alias sees it
Console.WriteLine($"after p += q: p = {p}, alias = {alias}, same object: {ReferenceEquals(p, alias)}");

Polynomial r = new Polynomial { [3] = 0, [1] = 3, [0] = 0, [2] = 3 };
Console.WriteLine($"r = {r}, degree {r.Degree}, r == p: {r == p}, same hash: {r.GetHashCode() == p.GetHashCode()}");
p[2] -= 3;                      // through the indexer: get, subtract, set
Console.WriteLine($"after p[2] -= 3: {p}, degree {p.Degree}");

sealed class Polynomial : IEquatable<Polynomial>
{
    private long[] coefficients = [];   // coefficients[i] multiplies x^i

    public int Degree
    {
        get
        {
            for (int i = coefficients.Length - 1; i >= 0; i--)
                if (coefficients[i] != 0) return i;
            return 0;
        }
    }

    public long this[int power]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfNegative(power);
            return power < coefficients.Length ? coefficients[power] : 0;
        }
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(power);
            if (power >= coefficients.Length)
            {
                long[] larger = new long[power + 1];
                coefficients.CopyTo(larger, 0);
                coefficients = larger;
            }
            coefficients[power] = value;
        }
    }

    public long Evaluate(long x)
    {
        long result = 0;
        for (int i = coefficients.Length - 1; i >= 0; i--) result = result * x + coefficients[i];
        return result;
    }

    public static Polynomial operator +(Polynomial a, Polynomial b)
    {
        Polynomial result = new Polynomial();
        int length = Math.Max(a.coefficients.Length, b.coefficients.Length);
        for (int i = length - 1; i >= 0; i--) result[i] = a[i] + b[i];
        return result;
    }

    public static Polynomial operator *(Polynomial a, Polynomial b)
    {
        Polynomial result = new Polynomial();
        for (int i = 0; i < a.coefficients.Length; i++)
            for (int j = 0; j < b.coefficients.Length; j++)
                result[i + j] += a[i] * b[j];
        return result;
    }

    public void operator +=(Polynomial other)
    {
        for (int i = other.coefficients.Length - 1; i >= 0; i--) this[i] += other[i];
    }

    public bool Equals(Polynomial? other)
    {
        if (other is null) return false;
        int length = Math.Max(coefficients.Length, other.coefficients.Length);
        for (int i = 0; i < length; i++)
            if (this[i] != other[i]) return false;     // trailing zeros do not matter
        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as Polynomial);

    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        for (int i = 0; i <= Degree; i++) hash.Add(this[i]);
        return hash.ToHashCode();
    }

    public static bool operator ==(Polynomial? a, Polynomial? b) => a is null ? b is null : a.Equals(b);
    public static bool operator !=(Polynomial? a, Polynomial? b) => !(a == b);

    public override string ToString()
    {
        string text = "";
        for (int i = Degree; i >= 0; i--)
        {
            long c = this[i];
            if (c == 0 && (i > 0 || text.Length > 0)) continue;
            string sign = c < 0 ? (text.Length == 0 ? "-" : " - ") : (text.Length == 0 ? "" : " + ");
            long size = Math.Abs(c);
            string number = size == 1 && i > 0 ? "" : size.ToString();
            string power = i == 0 ? "" : i == 1 ? "x" : $"x^{i}";
            text += sign + number + power;
        }
        return text;
    }
}
