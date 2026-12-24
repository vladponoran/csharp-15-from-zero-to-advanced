// Listing 6.16: line endings
string windows = "one\r\ntwo\r\nthree";
string unix = "one\ntwo\nthree";
string mixed = "one\r\ntwo\nthree\r";

static string Visible(string s) => s.Replace("\r", "\\r").Replace("\n", "\\n");

Console.WriteLine($"Environment.NewLine here: {Visible(Environment.NewLine)}");
Console.WriteLine($"Split('\\n') on Windows text: {Visible(string.Join(" | ", windows.Split('\n')))}");
Console.WriteLine($"Split([\"\\r\\n\", \"\\n\"]):  {Visible(string.Join(" | ", mixed.Split(["\r\n", "\n"], StringSplitOptions.None)))}");

string normalized = mixed.ReplaceLineEndings("\n");
Console.WriteLine($"ReplaceLineEndings(\"\\n\"): {Visible(normalized)}");
Console.WriteLine($"ReplaceLineEndings():     {Visible(unix.ReplaceLineEndings())}");

StringReader reader = new(mixed);
int lineCount = 0;
string joined = "";
string? line = reader.ReadLine();
while (line != null)
{
    lineCount++;
    joined += (lineCount == 1 ? "" : " | ") + line;
    line = reader.ReadLine();
}
Console.WriteLine($"StringReader.ReadLine: {lineCount} lines: {joined}");
Console.WriteLine($"Windows and Unix text equal after normalizing: {windows.ReplaceLineEndings("\n") == unix}");
