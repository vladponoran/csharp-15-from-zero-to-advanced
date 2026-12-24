// Listing 11.16: the same Try method with and without [NotNullWhen(true)]
using System.Diagnostics.CodeAnalysis;

if (TryPlain(out string? first))
{
    Console.WriteLine(first.Length);                // CS8602: the compiler does not know
}
if (TryAnnotated(out string? second))
{
    Console.WriteLine(second.Length);               // no warning
}

static bool TryPlain(out string? result)
{
    result = "x";
    return true;
}

static bool TryAnnotated([NotNullWhen(true)] out string? result)
{
    result = "x";
    return true;
}
