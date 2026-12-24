#if REHEARSAL
namespace Library;

// Checks that are wrong on purpose. They exist only in a build with -p:Rehearse=true.
public static class Rehearsal
{
    [SelfCheck("line.Split(';') is enough")]
    public static string? Simple() => FormatChecks.Difference(line => line.Split(';'));

    [SelfCheck("a check with a wrong form is noticed")]
    public static bool Wrong(int number) => number > 0;
}
#endif
