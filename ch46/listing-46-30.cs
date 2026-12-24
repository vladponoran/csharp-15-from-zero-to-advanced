// Listing 46.30: ref fields, and a reader that must not be copied
using System.Text.Json;

int copies = 3, missing = 0;
var counter = new Counter(ref copies);
counter.Add(2);
Counter other = counter;                                       // a copy of the reference, not of the number
other.Add(5);
Console.WriteLine($"copies: {copies}");
other.Target = ref missing;                                    // now it is a name for another variable
other.Add(1);
Console.WriteLine($"copies: {copies}, missing: {missing}, without a variable: {default(Counter).IsNothing}");

var reader = new Utf8JsonReader("""{"title":"Dune","year":1965}"""u8);
Skip(reader);
Console.WriteLine($"after a call with a copy: {reader.TokenType}, {reader.BytesConsumed} bytes");
SkipRef(ref reader);
Console.WriteLine($"after a call with ref:    {reader.TokenType}, {reader.BytesConsumed} bytes: {reader.GetString()}");

static void Skip(Utf8JsonReader reader)
{
    while (reader.Read() && reader.TokenType != JsonTokenType.String) { }
}

static void SkipRef(ref Utf8JsonReader reader)
{
    while (reader.Read() && reader.TokenType != JsonTokenType.String) { }
}

ref struct Counter(ref int target)
{
    public ref int Target = ref target;                        // a field that is another name for a variable

    public readonly bool IsNothing => System.Runtime.CompilerServices.Unsafe.IsNullRef(ref Target);

    public readonly void Add(int number) => Target += number;  // changes the variable, not the field
}
