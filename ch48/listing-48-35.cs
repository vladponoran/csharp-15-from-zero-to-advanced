// Listing 48.35: methods that cannot be conditional
using System.Diagnostics;

Log.Write();

static class Log
{
    [Conditional("AUDIT")] public static void Write() { }
    [Conditional("AUDIT")] public static int Count() => 1;
    [Conditional("AUDIT")] public static void Next(out int number) => number = 1;
    [Conditional("AUDIT || DEBUG")] public static void Either() { }
}

class Printer : IPrinter
{
    [Conditional("AUDIT")] public void Print() { }
    [Conditional("AUDIT")] public override string ToString() => "printer";
}

interface IPrinter { void Print(); }
