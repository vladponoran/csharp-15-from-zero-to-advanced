// Exercise 21.2: semantic versions that compare and sort correctly
SemanticVersion[] versions =
[
    (SemanticVersion)"1.10.0",
    (SemanticVersion)"1.9.3",
    (SemanticVersion)"2.0.0-rc.1",
    (SemanticVersion)"1.0.0",
    (SemanticVersion)"2.0.0",
    (SemanticVersion)"1.0.0-beta",
    (SemanticVersion)"2.0.0-alpha",
];
Array.Sort(versions);
Console.WriteLine(string.Join(" < ", versions));

SemanticVersion a = (SemanticVersion)"1.10.0";
SemanticVersion b = (SemanticVersion)" 1.10.0 ";
Console.WriteLine($"1.10.0 > 1.9.3: {a > (SemanticVersion)"1.9.3"}, as strings: {string.CompareOrdinal("1.10.0", "1.9.3") > 0}");
Console.WriteLine($"a == b: {a == b}, a.Equals(b): {a.Equals(b)}, same hash: {a.GetHashCode() == b.GetHashCode()}");
Console.WriteLine($"2.0.0-rc.1 < 2.0.0: {(SemanticVersion)"2.0.0-rc.1" < (SemanticVersion)"2.0.0"}");

foreach (string text in new[] { "1.2", "1.x.3", "-1.0.0" })
{
    try
    {
        SemanticVersion v = (SemanticVersion)text;
    }
    catch (FormatException e)
    {
        Console.WriteLine(e.Message);
    }
}

sealed class SemanticVersion : IEquatable<SemanticVersion>, IComparable<SemanticVersion>
{
    private SemanticVersion(int major, int minor, int patch, string preRelease)
    {
        Major = major; Minor = minor; Patch = patch; PreRelease = preRelease;
    }

    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }
    public string PreRelease { get; }   // "" for a release

    public static explicit operator SemanticVersion(string text)
    {
        string trimmed = text.Trim();
        int dash = trimmed.IndexOf('-');
        string core = dash < 0 ? trimmed : trimmed[..dash];
        string pre = dash < 0 ? "" : trimmed[(dash + 1)..];
        string[] parts = core.Split('.');
        if (parts.Length != 3
            || !int.TryParse(parts[0], out int major) || major < 0
            || !int.TryParse(parts[1], out int minor) || minor < 0
            || !int.TryParse(parts[2], out int patch) || patch < 0
            || (dash >= 0 && pre.Length == 0))
        {
            throw new FormatException($"'{text}' is not a semantic version.");
        }
        return new SemanticVersion(major, minor, patch, pre);
    }

    public int CompareTo(SemanticVersion? other)
    {
        if (other is null) return 1;
        int result = (Major, Minor, Patch).CompareTo((other.Major, other.Minor, other.Patch));
        if (result != 0) return result;
        if (PreRelease == other.PreRelease) return 0;
        if (PreRelease.Length == 0) return 1;          // a release follows its pre-releases
        if (other.PreRelease.Length == 0) return -1;
        return string.CompareOrdinal(PreRelease, other.PreRelease);
    }

    public bool Equals(SemanticVersion? other) => other is not null && CompareTo(other) == 0;
    public override bool Equals(object? obj) => Equals(obj as SemanticVersion);
    public override int GetHashCode() => HashCode.Combine(Major, Minor, Patch, PreRelease);

    public static bool operator ==(SemanticVersion? a, SemanticVersion? b) => a is null ? b is null : a.Equals(b);
    public static bool operator !=(SemanticVersion? a, SemanticVersion? b) => !(a == b);
    public static bool operator <(SemanticVersion? a, SemanticVersion? b) => Compare(a, b) < 0;
    public static bool operator >(SemanticVersion? a, SemanticVersion? b) => Compare(a, b) > 0;
    public static bool operator <=(SemanticVersion? a, SemanticVersion? b) => Compare(a, b) <= 0;
    public static bool operator >=(SemanticVersion? a, SemanticVersion? b) => Compare(a, b) >= 0;

    private static int Compare(SemanticVersion? a, SemanticVersion? b) =>
        a is null ? (b is null ? 0 : -1) : a.CompareTo(b);

    public override string ToString() =>
        PreRelease.Length == 0 ? $"{Major}.{Minor}.{Patch}" : $"{Major}.{Minor}.{Patch}-{PreRelease}";
}
