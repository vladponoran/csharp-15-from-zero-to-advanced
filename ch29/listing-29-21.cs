// Listing 29.21: what a lambda cannot capture (build only)
int[] shelf = [1, 2, 3];
ref int first = ref shelf[0];
Action changeFirst = () => first++;                       // a ref local
Span<int> window = shelf.AsSpan(0, 2);
Func<int> firstInWindow = () => window[0];                // a ref struct (Span<T>)

static void Bump(ref int value)
{
    Action later = () => value++;                         // a ref parameter
}

struct Tally
{
    private int count;
    public Action Incrementer() => () => count++;         // this, inside a struct
}
