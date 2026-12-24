// Listing 19.23: the methods of Enum: names, values, parsing and formatting
Console.WriteLine($"names:  {string.Join(", ", Enum.GetNames<Priority>())}");
Console.Write("values:");
foreach (Priority value in Enum.GetValues<Priority>())
{
    Console.Write($" {value}={(int)value}");
}
Console.WriteLine();
Console.WriteLine($"Direction values: {string.Join(", ", Enum.GetValues<Direction>())}");
Console.WriteLine($"name of 3: {Enum.GetName((Priority)3)}, name of 4: {Enum.GetName((Priority)4) ?? "(null)"}");

Console.WriteLine($"IsDefined(High): {Enum.IsDefined(Priority.High)}, IsDefined((Priority)4): {Enum.IsDefined((Priority)4)}");

string[] inputs = ["High", "high", "42", " 2 ", "Low, High", "Highest", ""];
foreach (string input in inputs)
{
    bool parsed = Enum.TryParse(input, out Priority result);
    bool ignoringCase = Enum.TryParse(input, ignoreCase: true, out Priority result2);
    Console.WriteLine($"{"'" + input + "'",-13} TryParse: {parsed,-5} {result,-6} ignoreCase: {ignoringCase,-5} {result2}");
}

Console.WriteLine(Read("Normal"));
Console.WriteLine(Read("7"));

try
{
    Priority bad = Enum.Parse<Priority>("Highest");
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

Priority p = Priority.High;
Console.WriteLine($"G: {p:G}  D: {p:D}  X: {p:X}  F: {p:F}");
Console.WriteLine($"undefined: {(Priority)4:G} {(Priority)4:D} {(Priority)4:X}");
Console.WriteLine($"nameof: {nameof(Priority.High)}");

static string Read(string text)
{
    if (Enum.TryParse(text, ignoreCase: true, out Priority p) && Enum.IsDefined(p))
    {
        return $"'{text}' is {p}";
    }
    return $"'{text}' is not a priority";
}

enum Direction
{
    Backward = -1,
    Stop = 0,
    Forward = 1
}

enum Priority
{
    Low = 1,
    Normal = 2,
    High = 3
}
