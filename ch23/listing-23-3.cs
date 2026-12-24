// Listing 23.3: extension methods that the compiler refuses (build only)
Console.WriteLine("ok".Echo());

class NotStatic                                       // CS1106: not a static class
{
    public static string A(this string s) => s;
}
static class Generic<T>                               // CS1106: a generic class
{
    public static string B(this string s) => s;
}
static class Outer
{
    static class Inner                                // CS1109: a nested class
    {
        public static string C(this string s) => s;
    }
}
static class Rules
{
    public static string Echo(this string s) => s;
    public string D(this string s) => s;                  // CS1105 and CS0708: not static
    public static void E(int count, this string s) { }    // CS1100: this on the second parameter
    public static void F(this string s, this int n) { }   // CS1100
    public static void G(params this string[] s) { }      // CS1104: this with params
    public static void H(this ref string s) { }           // CS8337: ref on a reference type
    public static int I(this in string s) => s.Length;    // CS8338: in on a reference type
}
