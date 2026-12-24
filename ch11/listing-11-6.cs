// Listing 11.6: nullable reference types: annotations and flow analysis
string?[] inputs = ["  Ada  ", null, "", "Grace"];

foreach (string? input in inputs)
{
    Console.WriteLine($"{Describe(input),-22} | {LengthOrZero(input)} | {Greeting(input)} | {Initial(input)}");
}

string? title = null;
title ??= "untitled";                               // after ??=, title is not null
Console.WriteLine($"title.Length = {title.Length}");

string required = Require(inputs[3], "inputs[3]");  // Require returns a non-nullable string
Console.WriteLine($"required = {required}, required.Length = {required.Length}");

static string Describe(string? text)
{
    if (text is null)
    {
        return "null";                              // after this, text is not null
    }
    return $"\"{text}\" (length {text.Length})";
}

static int LengthOrZero(string? text) => text is not null ? text.Length : 0;

static string Greeting(string? name)
{
    string shown = string.IsNullOrWhiteSpace(name) ? "stranger" : name.Trim();
    return $"Hello, {shown}!";
}

static char Initial(string? name)
{
    if (name != null && name.Trim().Length > 0)     // && evaluates the right side only for non-null
    {
        return char.ToUpperInvariant(name.Trim()[0]);
    }
    return '-';
}

static string Require(string? value, string what)
{
    if (value is null)
    {
        throw new ArgumentNullException(what);      // the method ends here for null
    }
    return value;                                   // so no warning about a possible null return
}
