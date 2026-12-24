// Listing 46.27: scoped
Span<char> buffer = new char[16];                              // a line with this buffer may go anywhere
var line = new Line(buffer);
line.Add("Dune");
line.Add(" ");

Span<char> year = stackalloc char[4];
1965.TryFormat(year, out _);
line.Add(year);                                                // possible only because the parameter is scoped
Console.WriteLine($"[{line.Text}]");

Span<int> numbers = [3, 9, 4];                                 // the compiler may put them on the stack
Console.WriteLine(Largest(numbers));
ref int largest = ref LargestOf(numbers);
largest = 0;
Console.WriteLine($"{numbers[0]} {numbers[1]} {numbers[2]}");

static int Largest(scoped ReadOnlySpan<int> values) => values.Max();

static ref int LargestOf(Span<int> values)                     // the result is part of the argument
{
    ref int largest = ref values[0];
    foreach (ref int value in values)
    {
        if (value > largest)
        {
            largest = ref value;
        }
    }
    return ref largest;
}

// Writes into a buffer that somebody else provides
ref struct Line(Span<char> buffer)
{
    private readonly Span<char> buffer = buffer;
    private int length;

    public readonly ReadOnlySpan<char> Text => buffer[..length];

    public void Add(scoped ReadOnlySpan<char> text)            // copies the text and does not keep the view
    {
        text.CopyTo(buffer[length..]);
        length += text.Length;
    }
}
