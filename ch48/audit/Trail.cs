using System.Diagnostics;

static class Trail
{
    [Conditional("AUDIT"), Conditional("DEBUG")]        // one of the two symbols is enough
    public static void Write(string text) => Console.WriteLine($"  audit: {text}");
}
