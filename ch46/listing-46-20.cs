// Listing 46.20: a buffer on the stack, or a large one on the heap
Console.WriteLine(Digits("978-0-441-01359-3"));
Console.WriteLine(Digits(new string('-', 5_000) + "42"));

long before = GC.GetAllocatedBytesForCurrentThread();
int count = CountDigits("978-0-441-01359-3");
long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"{count} digits, {bytes} bytes allocated");

static string Digits(ReadOnlySpan<char> text)
{
    const int Limit = 128;                                     // a constant, and small: 256 bytes
    Span<char> buffer = text.Length <= Limit ? stackalloc char[Limit] : new char[text.Length];
    return buffer[..CopyDigits(text, buffer)].ToString();
}

static int CountDigits(ReadOnlySpan<char> text)
{
    Span<char> buffer = stackalloc char[32];
    return CopyDigits(text, buffer);
}

static int CopyDigits(ReadOnlySpan<char> source, Span<char> target)
{
    int length = 0;
    foreach (char c in source)
    {
        if (char.IsAsciiDigit(c))
        {
            target[length++] = c;
        }
    }
    return length;
}
