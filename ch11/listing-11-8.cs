// Listing 11.8: what flow analysis learns, and what it cannot see
string text = "known";                              // not null
if (text is null)                                   // a null check makes the compiler assume "maybe null"
{
    Console.WriteLine("impossible");
}
Console.WriteLine(text.Length);                     // CS8602 here

string? maybe = FindName("x");
Console.WriteLine(maybe.Length);                    // CS8602: reported once...
Console.WriteLine(maybe.ToUpper());                 // ...then assumed not null: no second warning

string[] names = new string[3];
Console.WriteLine(names[0].Length);                 // no warning, but names[0] is null

static string? FindName(string prefix) => prefix == "a" ? "Ana" : null;
