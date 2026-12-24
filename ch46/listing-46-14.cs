// Listing 46.14: what the compiler refuses around using (build only)
using var list = new List<string>();                           // 1. nothing to dispose of
using var writer = new StringWriter();
writer = new StringWriter();                                   // 2. the variable is read-only
using var parts = new Parts();                                 // 3. a method Dispose without the interface

switch (args.Length)
{
    case 0:
        using var late = new StringWriter();                   // 4. not directly in a case
        break;
}

class Parts
{
    public void Dispose() { }
}

class Cupboard
{
    ~Cupboard() { }

    public void Close() => Finalize();                         // 5. nobody calls it but the runtime
}
