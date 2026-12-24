// Exercise 11.5 (solution): the program without warnings
Console.SetIn(new StringReader("Ada\n\n"));

string? name = Console.ReadLine();                  // ReadLine may return null: string?
string? city = Console.ReadLine();
string? country = Console.ReadLine();               // the input has no third line

Console.WriteLine($"name: {name?.ToUpper() ?? "(none)"}");
Console.WriteLine($"city: {city}");                 // a null in a hole is harmless
Console.WriteLine($"country length: {LengthOf(country)}");

string label = Label(name);
Console.WriteLine($"label: {label}");

string[] parts = new string[2];
parts[0] = name ?? "";                              // a non-null value for each element
parts[1] = city ?? "";
Console.WriteLine($"parts: [{string.Join("|", parts)}]");

static int LengthOf(string? text) => text?.Length ?? 0;

static string Label(string? text) => string.IsNullOrEmpty(text) ? "unknown" : $"<{text}>";
