// Listing 46.24: where a ref struct may not go (build only)
Span<int> numbers = stackalloc int[3];

object boxed = numbers;                                        // 1. a box is on the heap
Span<int>[] many = new Span<int>[2];                           // 2. so are the elements of an array
List<Span<int>> list = new();                                  // 3. and the inside of a list
Action later = () => numbers[0] = 1;                           // 4. and what a lambda captures
Console.WriteLine(FirstOf(numbers) + Local());                 // allowed: a parameter
IDisposable view = new View { Text = "Dune" };                 // 5. an interface needs a box, too

int FirstOf(ReadOnlySpan<int> values) => values[0];

int Local() => numbers.Length;                                 // 6. a local function captures as well

ref struct View : IDisposable
{
    public ReadOnlySpan<char> Text;                            // allowed
    public readonly void Dispose() { }
}
