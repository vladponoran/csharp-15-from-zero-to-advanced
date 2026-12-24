// Exercise 19.4: Unix-style permissions
string[] texts = ["rwxr-xr-x", "rw-r-----", "r--------", "rwxrwxrwx", "rwq------", "rw-"];
foreach (string text in texts)
{
    try
    {
        Mode mode = Mode.Parse(text);
        Console.WriteLine($"{text}: octal {mode.Octal}, owner {mode.Owner}, group {mode.Group}, others {mode.Others}");
    }
    catch (FormatException e)
    {
        Console.WriteLine($"{text}: {e.Message}");
    }
}

Mode file = Mode.Parse("rw-r--r--");
Mode shared = file.WithOthers(file.Others | Rights.Write);
Console.WriteLine($"{file} -> {shared}");
Mode locked = shared.WithGroup(Rights.None).WithOthers(Rights.None);
Console.WriteLine($"locked: {locked} ({locked.Octal})");
Console.WriteLine($"owner can write: {locked.Owner.HasFlag(Rights.Write)}, others can read: {(locked.Others & Rights.Read) != 0}");

[Flags]
enum Rights : byte
{
    None = 0,
    Execute = 1,
    Write = 2,
    Read = 4,
    All = Read | Write | Execute
}

readonly struct Mode(Rights owner, Rights group, Rights others)
{
    public Rights Owner { get; } = owner;
    public Rights Group { get; } = group;
    public Rights Others { get; } = others;

    public string Octal => $"{(int)Owner}{(int)Group}{(int)Others}";

    public Mode WithGroup(Rights rights) => new Mode(Owner, rights, Others);

    public Mode WithOthers(Rights rights) => new Mode(Owner, Group, rights);

    public override string ToString() => Format(Owner) + Format(Group) + Format(Others);

    public static Mode Parse(string text)
    {
        if (text.Length != 9)
        {
            throw new FormatException("Expected 9 characters, such as rwxr-xr-x.");
        }
        return new Mode(ParseGroup(text, 0), ParseGroup(text, 3), ParseGroup(text, 6));
    }

    private static Rights ParseGroup(string text, int start)
    {
        Rights rights = Rights.None;
        rights |= ParseOne(text[start], 'r', Rights.Read);
        rights |= ParseOne(text[start + 1], 'w', Rights.Write);
        rights |= ParseOne(text[start + 2], 'x', Rights.Execute);
        return rights;
    }

    private static Rights ParseOne(char c, char letter, Rights right)
    {
        if (c == letter)
        {
            return right;
        }
        if (c == '-')
        {
            return Rights.None;
        }
        throw new FormatException($"Unexpected '{c}' where '{letter}' or '-' was expected.");
    }

    private static string Format(Rights rights) =>
        $"{(rights.HasFlag(Rights.Read) ? 'r' : '-')}{(rights.HasFlag(Rights.Write) ? 'w' : '-')}{(rights.HasFlag(Rights.Execute) ? 'x' : '-')}";
}
