namespace Library;

// The fields of a line one after the other, by the rules of Fields.Split, but as views of the line.
public ref struct FieldReader(ReadOnlySpan<char> line)
{
    private ReadOnlySpan<char> rest = line;
    private bool finished;

    // True if the quotation marks do not fit together. Nothing more can be read then.
    public bool IsBroken { get; private set; }

    // A field in quotation marks is delivered as it stands in the line, with the marks.
    public bool TryRead(out ReadOnlySpan<char> field)
    {
        field = default;
        if (finished)
        {
            return false;
        }
        int end = rest is ['"', ..] ? EndOfQuoted(rest) : rest.IndexOf(';') is >= 0 and int semicolon ? semicolon : rest.Length;
        if (end < 0 || rest[..end] is not ['"', ..] && rest[..end].Contains('"'))
        {
            IsBroken = finished = true;
            return false;
        }
        field = rest[..end];
        finished = end == rest.Length;                                        // no semicolon behind it: the last field
        rest = finished ? default : rest[(end + 1)..];
        return true;
    }

    // The place behind the closing quotation mark, where a semicolon or the end of the line has to be; otherwise -1.
    private static int EndOfQuoted(ReadOnlySpan<char> text)
    {
        int i = 1;
        while (text[i..].IndexOf('"') is >= 0 and int next)
        {
            i += next + 1;
            if (i == text.Length || text[i] == ';')
            {
                return i;
            }
            if (text[i] != '"')
            {
                return -1;
            }
            i++;                                                              // two marks stand for one
        }
        return -1;
    }
}
