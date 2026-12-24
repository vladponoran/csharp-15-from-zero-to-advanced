// Listing 46.23: Memory, a view that may be kept
using System.Text;

using var stream = new MemoryStream(Encoding.UTF8.GetBytes("Dune;Emma;Kim;Persuasion"));
Console.WriteLine($"semicolons: {await CountAsync(stream, (byte)';')}");

string line = "978-0441013593;Dune;Herbert;1965";
var entry = new Entry(line.AsMemory(15, 4), line.AsMemory(28));    // two views of the same text
Console.WriteLine($"{entry.Title}, {entry.Year.Length} characters for the year, {int.Parse(entry.Year.Span) + 1}");

int[] numbers = [1, 2, 3, 4, 5, 6];
Memory<int> right = numbers.AsMemory()[3..];
Task<int> left = Task.Run(() => Sum(numbers.AsMemory(0, 3)));      // a lambda may capture a Memory
Console.WriteLine($"{await left} + {Sum(right)}");

static async Task<int> CountAsync(Stream stream, byte wanted)
{
    Memory<byte> buffer = new byte[8];
    int count = 0, read;
    while ((read = await stream.ReadAsync(buffer)) > 0)
    {
        count += buffer.Span[..read].Count(wanted);                // the span lives only until the next await
    }
    return count;
}

static int Sum(ReadOnlyMemory<int> values)
{
    int sum = 0;
    foreach (int value in values.Span)
    {
        sum += value;
    }
    return sum;
}

sealed record Entry(ReadOnlyMemory<char> Title, ReadOnlyMemory<char> Year);
