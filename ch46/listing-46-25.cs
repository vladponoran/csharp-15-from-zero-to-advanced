#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.25: a ref struct of our own, and foreach over it
string text = "Dune;Emma;;Kim";
foreach (ReadOnlySpan<char> field in new FieldList(text, ';'))
{
    Console.Write($"[{field}] ");
}
Console.WriteLine();

Letters(text);
long before = GC.GetAllocatedBytesForCurrentThread();
int letters = Letters(text);
long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"{letters} letters, {bytes} bytes allocated");

// The compiler calls Dispose at the end of the loop, although there is no interface
foreach (int number in new Countdown(3))
{
    Console.Write($"{number} ");
}

static int Letters(string text)
{
    int count = 0;
    foreach (ReadOnlySpan<char> field in new FieldList(text, ';'))
    {
        count += field.Length;
    }
    return count;
}

// The parts of a text between the separators, as views of the text
readonly ref struct FieldList(ReadOnlySpan<char> text, char separator)
{
    private readonly ReadOnlySpan<char> text = text;
    private readonly char separator = separator;

    public Enumerator GetEnumerator() => new(text, separator);

    public ref struct Enumerator(ReadOnlySpan<char> text, char separator)
    {
        private ReadOnlySpan<char> rest = text;
        private bool finished;

        public ReadOnlySpan<char> Current { get; private set; }

        public bool MoveNext()
        {
            if (finished)
            {
                return false;
            }
            int end = rest.IndexOf(separator);
            finished = end < 0;                                // this is the last field
            Current = finished ? rest : rest[..end];
            rest = finished ? default : rest[(end + 1)..];
            return true;
        }
    }
}

ref struct Countdown(int start)
{
    public int Current { get; private set; } = start + 1;

    public readonly Countdown GetEnumerator() => this;

    public bool MoveNext() => --Current > 0;

    public readonly void Dispose() => Console.WriteLine("... finished");
}
