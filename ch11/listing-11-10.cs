// Listing 11.10: what nullable annotations do not do: contexts, run time and arrays
string?[] maybeNames = ["Ana", null];               // the elements may be null
string[]? noArray = null;                           // the array itself may be null
Console.WriteLine($"maybeNames[1] is null: {maybeNames[1] is null}, noArray is null: {noArray is null}");

string[] names = new string[2];                     // string elements, yet both are null
Console.WriteLine($"names[0] is null: {names[0] is null} (the compiler does not track array elements)");

string? annotated = "text";
string plain = "text";
Console.WriteLine($"same run-time type: {annotated.GetType() == plain.GetType()}, {annotated.GetType().Name}");

Console.WriteLine($"OldStyleLength(null) = {OldStyleLength(null)}");
try
{
    Console.WriteLine(Shout(null!));                // ! hides the warning; nothing stops the null
}
catch (NullReferenceException)
{
    Console.WriteLine("Shout(null!): NullReferenceException inside Shout");
}

static string Shout(string text) => text.ToUpper() + "!";   // no run-time check is generated

#nullable disable
static int OldStyleLength(string text)              // oblivious: no annotations, no warnings
{
    return text == null ? -1 : text.Length;
}
#nullable restore
