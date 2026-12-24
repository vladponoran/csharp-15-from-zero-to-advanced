using System.Security.Cryptography;
using System.Text;

namespace Prints;

// A short code that changes when the text of a catalog entry changes.
public sealed record Fingerprint(string Title, string Code)
{
    // Which of the three assemblies is this?
    public const string BuiltFor =
#if NET11_0_OR_GREATER
        ".NET 11 or later";
#elif NET10_0_OR_GREATER
        ".NET 10";
#else
        ".NET Standard 2.0";
#endif

    public static Fingerprint Of(string entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        byte[] bytes = Encoding.UTF8.GetBytes(entry);
#if NET
        string code = Convert.ToHexString(SHA256.HashData(bytes));
#else
        using var sha = SHA256.Create();
        string code = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
#endif
        return new(FirstField(entry.AsSpan()).ToString(), code.Substring(0, 12));
    }

    // The same code for all targets: spans come from .NET, or from the package.
    private static ReadOnlySpan<char> FirstField(ReadOnlySpan<char> entry)
    {
        int end = entry.IndexOf(';');
        return end < 0 ? entry : entry.Slice(0, end);
    }
}
