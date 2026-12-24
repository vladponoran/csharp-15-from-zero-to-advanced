#!/usr/bin/env dotnet
// Listing 46.18: methods of .NET that work with spans
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

// Writing into memory that is already there
Span<char> buffer = stackalloc char[40];
int length = 0;
if (new DateOnly(2027, 3, 26).TryFormat(buffer, out int written, "yyyy-MM-dd", CultureInfo.InvariantCulture))
{
    length = written;
}
if (buffer[length..].TryWrite(CultureInfo.InvariantCulture, $" fine: {2.5m:F2}", out written))
{
    length += written;
}
Console.WriteLine($"[{buffer[..length]}], 7 digits into 3 places: {1234567.TryFormat(buffer[..3], out _)}");

// Bytes: a u8 literal is a view of the program file, and allocates nothing
ReadOnlySpan<byte> request = "GET /books/dune HTTP/1.1"u8;
bool isGet = request.StartsWith("GET "u8);
ReadOnlySpan<byte> path = request["GET ".Length..];
path = path[..path.IndexOf((byte)' ')];
Console.WriteLine($"GET: {isGet}, path: {Encoding.UTF8.GetString(path)}, {request.Length} bytes");

// Streams read into a part of a buffer
using var stream = new MemoryStream("Dune, Emma, Kim"u8.ToArray());
Span<byte> bytes = stackalloc byte[32];
int read = stream.ReadAtLeast(bytes[2..], 4, throwOnEndOfStream: false);
Console.WriteLine($"{read} bytes read, behind two free places: {bytes[0]} {bytes[1]} {bytes[2]}");

// A regular expression without Match objects
ReadOnlySpan<char> text = "Dune (1965), Emma (1815) and Kim (1901)";
int sum = 0;
foreach (ValueMatch match in Years.In.EnumerateMatches(text))
{
    sum += int.Parse(text.Slice(match.Index, match.Length));
}
Console.WriteLine($"sum of the years: {sum}");

static partial class Years
{
    [GeneratedRegex("[0-9]{4}")]
    public static partial Regex In { get; }
}
