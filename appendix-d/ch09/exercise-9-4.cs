// Exercise 9.4 (solution): optional parameters and named arguments
Console.WriteLine(Repeat("ab"));
Console.WriteLine(Repeat("ab", 4));
Console.WriteLine(Repeat("ab", separator: "-"));
Console.WriteLine(Repeat(times: 3, text: "ha", separator: ""));
Console.WriteLine($"[{Repeat("x", 0)}]");

static string Repeat(string text, int times = 2, string separator = " ")
{
    string result = "";
    for (int i = 0; i < times; i++)
    {
        if (i > 0)
        {
            result += separator;
        }
        result += text;
    }
    return result;
}
