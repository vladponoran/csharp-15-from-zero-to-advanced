// Exercise 41.2: the last lines of a long file
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string folder = Directory.CreateDirectory("files-exercise-41-2").FullName;
string path = Path.Combine(folder, "log.txt");

File.WriteAllLines(path, Enumerable.Range(1, 200_000).Select(n => $"entry {n}: Ionuț plătește 5 €"));
var (lines, bytes) = LastLines(path, 3);
Console.WriteLine($"{string.Join("\n", lines)}\n{bytes} of {new FileInfo(path).Length} bytes looked at");

// Compared with the simple solution, for small files of every shape
var random = new Random(41);
int wrong = 0;
for (int round = 0; round < 500; round++)
{
    string text = string.Concat(Enumerable.Range(0, random.Next(12)).Select(_ => random.Next(3) == 0 ? "\n" : random.Next(2) == 0 ? "ab" : "ț\r\n"));
    File.WriteAllText(path, text);
    int count = random.Next(5);
    wrong += LastLines(path, count, blockSize: 1 + random.Next(7)).Lines.SequenceEqual(File.ReadAllLines(path).TakeLast(count)) ? 0 : 1;
}
Console.WriteLine($"wrong answers: {wrong} of 500");
Directory.Delete(folder, recursive: true);

static (List<string> Lines, long Bytes) LastLines(string path, int count, int blockSize = 4_096)
{
    if (count <= 0)
    {
        return ([], 0);
    }
    using FileStream stream = File.OpenRead(path);
    byte[] block = new byte[blockSize];
    long start = 0, position = stream.Length;
    int found = 0;
    while (position > 0 && start == 0)
    {
        int size = (int)Math.Min(blockSize, position);
        position -= size;
        stream.Position = position;
        stream.ReadExactly(block, 0, size);
        for (int i = size - 1; i >= 0; i--)
        {
            // The line feed at the very end belongs to the last line. Each one before it ends the line before.
            if (block[i] == '\n' && position + i < stream.Length - 1 && ++found == count)
            {
                start = position + i + 1;
                break;
            }
        }
    }
    long bytes = stream.Length - position;
    stream.Position = start;
    using var reader = new StreamReader(stream);
    var lines = new List<string>();
    while (reader.ReadLine() is string line)
    {
        lines.Add(line);
    }
    return (lines, bytes);
}
