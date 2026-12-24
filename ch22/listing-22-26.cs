// Listing 22.26: hand-written unions that break the pattern (build only)
using System.Runtime.CompilerServices;

NoValue a = 1;

[Union] public struct NoValue { public NoValue(int v) { } }            // CS9386: no Value
[Union] public struct HiddenValue                                      // CS9386: not public
{
    public HiddenValue(int v) { }
    private object? Value => null;
}
[Union] public struct WrongValueType                                   // CS9386: not object
{
    public WrongValueType(int v) { }
    public int Value => 0;
}
[Union] public struct NoConstructor { public object? Value => null; }  // CS9385
