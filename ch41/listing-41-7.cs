// Listing 41.7: a whole text file in one call, and what a line is
string folder = Directory.CreateDirectory("files-41-7").FullName;
string path = Path.Combine(folder, "titles.txt");

File.WriteAllLines(path, ["Dune", "Emma"]);                        // every line gets an end, the last one too
File.AppendAllText(path, "Kim");                                   // exactly this text, without an end
Show("WriteAllLines + AppendAllText");
File.AppendAllLines(path, ["Ulysses"]);                            // goes on where the file ends
Show("AppendAllLines");

File.WriteAllText(path, "one\ntwo\r\nthree\rfour\n\nsix\n");
Show("mixed line ends");
Console.WriteLine($"  Split('\\n') finds {File.ReadAllText(path).Split('\n').Length} parts");

File.WriteAllText(path, "");
Console.WriteLine($"an empty file has {File.ReadAllLines(path).Length} lines, one with a single line end has {CountAfter("\n")}");
Directory.Delete(folder, recursive: true);

int CountAfter(string text)
{
    File.WriteAllText(path, text);
    return File.ReadAllLines(path).Length;
}

void Show(string title)
{
    string text = File.ReadAllText(path), visible = text.Replace("\r", "\\r").Replace("\n", "\\n");
    Console.WriteLine($"{title}: {text.Length} characters: {visible}");
    Console.WriteLine($"  as lines: {string.Join(" | ", File.ReadAllLines(path))}");
}
