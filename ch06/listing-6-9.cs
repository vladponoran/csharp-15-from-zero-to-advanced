// Listing 6.9: escape sequences, verbatim strings and raw string literals
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Tab:\tA\tB\nNew line above, quote: \", backslash: \\");
Console.WriteLine("Unicode escapes: \u00E9 and \U0001F600");

string regular = "C:\\Users\\Ana\\Documents";
string verbatim = @"C:\Users\Ana\Documents";
Console.WriteLine($"{verbatim} | same text: {regular == verbatim}");
Console.WriteLine(@"He said ""hello"" and left.");

string multiLine = @"Line one
Line two";
Console.WriteLine(multiLine);

string json = """
    {
      "name": "Ana",
      "path": "C:\Temp",
      "quote": "She said "hi""
    }
    """;
Console.WriteLine(json);

string name = "Ana";
int age = 30;
string template = $$"""
    { "name": "{{name}}", "age": {{age}}, "braces": "{}" }
    """;
Console.WriteLine(template);

string oneLine = """A "raw" line with \n kept as two characters""";
Console.WriteLine(oneLine);
