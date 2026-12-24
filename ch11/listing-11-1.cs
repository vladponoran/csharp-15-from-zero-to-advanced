// Listing 11.1: what null is, and where NullReferenceException comes from
string? nothing = null;                             // a reference to no object
string empty = "";                                  // a real string of length 0
string[] names = new string[2];                     // elements start as null

Console.WriteLine($"empty.Length = {empty.Length}, nothing == null: {nothing == null}");
Console.WriteLine($"nothing is null: {nothing is null}, empty is null: {empty is null}, names[0] is null: {names[0] is null}");
Console.WriteLine($"in a hole: [{nothing}], concatenated: [{"a" + nothing + "b"}]");
Console.WriteLine($"IsNullOrEmpty: {string.IsNullOrEmpty(nothing)} {string.IsNullOrEmpty(empty)}, IsNullOrWhiteSpace(\"  \"): {string.IsNullOrWhiteSpace("  ")}");
Console.WriteLine($"Equals(nothing, null): {Equals(nothing, null)}, Equals(empty, nothing): {Equals(empty, nothing)}");

try
{
    Console.WriteLine(nothing!.Length);             // ! silences the compiler's warning (section 11.5)
}
catch (NullReferenceException e)
{
    Console.WriteLine($"nothing.Length: {e.GetType().Name}: {e.Message}");
}
try
{
    Console.WriteLine(names[1].ToUpper());          // no warning here, but still null
}
catch (NullReferenceException)
{
    Console.WriteLine("names[1].ToUpper(): NullReferenceException");
}
try
{
    Console.WriteLine(nothing!.Equals(empty));      // calling any method on null fails
}
catch (NullReferenceException)
{
    Console.WriteLine("nothing.Equals(empty): NullReferenceException");
}
