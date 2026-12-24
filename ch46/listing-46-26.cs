// Listing 46.26: a span may not live longer than its memory (build only)
Span<int> outer = new int[3];                                  // may hold a view of the heap
{
    Span<int> inner = stackalloc int[3];
    outer = inner;                                             // 1. the stack memory of the method is not for everybody
}
int[] array = [1, 2, 3];
Console.WriteLine(Views.Heap(array).Length + outer.Length);

static class Views
{
    public static Span<int> Heap(int[] values) => values.AsSpan(1);       // allowed: an array lives on the heap

    public static Span<int> Stack()
    {
        Span<int> values = stackalloc int[3];
        return values;                                         // 2. the memory is gone after the return
    }

    public static Span<int> Part()
    {
        Span<int> values = stackalloc int[3];
        return Keep(values);                                   // 3. the result could be a view of the argument
    }

    public static ref int Local()
    {
        int number = 1;
        return ref number;                                     // 4. the same with ref
    }

    public static Span<int> Break(scoped Span<int> values) => values;     // 5. scoped: this method has promised not to keep it

    private static Span<int> Keep(Span<int> values) => values[1..];
}
