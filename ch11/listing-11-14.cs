// Listing 11.14: patterns and switch with null
string?[] inputs = ["apple", "", null, "kiwi"];
foreach (string? input in inputs)
{
    string kind = input switch
    {
        null => "no text",                          // null must be handled before the discard
        "" => "empty text",
        string text when text.Length > 4 => "long text",   // the type pattern also means "not null"
        _ => "short text",
    };
    Console.WriteLine($"{Show(input),-8} -> {kind,-11} | is {{}}: {input is {},-5} | is not {{}}: {input is not {}}");
}

int?[] readings = [21, null, -4];
foreach (int? reading in readings)
{
    switch (reading)
    {
        case null:
            Console.WriteLine("reading: missing");
            break;
        case < 0:
            Console.WriteLine($"reading: {reading} below zero");
            break;
        case int value:                             // unwraps the int? into an int
            Console.WriteLine($"reading: {value} (an int now)");
            break;
    }
}

object? boxed = readings[1];                        // a nullable without a value boxes to null
Console.WriteLine($"boxed is null: {boxed is null}, boxed is int: {boxed is int}");

static string Show(string? text) => text is null ? "null" : $"\"{text}\"";
