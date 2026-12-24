// Listing 25.32: what a ref struct type argument forbids (build only)
Fragment title = new("Dune");
ITextPart part = title;                                    // CS0029: a ref struct cannot be boxed into an interface
Text.Strict(title);                                        // CS9244: Strict does not allow ref structs

static class Text
{
    public static int Strict<T>(T value) where T : ITextPart => value.Length;

    public static void Misuse<T>(T value) where T : ITextPart, allows ref struct
    {
        object boxed = value;                              // CS0029: boxing is impossible
        ITextPart asInterface = value;                     // CS0029: so is the conversion to the interface
        T[] many = new T[2];                               // CS0611: no arrays of a ref struct
        Strict(value);                                     // CS9244: the restriction must be passed on
    }
}

interface ITextPart { int Length { get; } }

ref struct Fragment(string text) : ITextPart
{
    public int Length => text.Length;
}
