#!/usr/bin/env dotnet
#:include ../ch45/LocalServer.cs
#:include StandIn.cs
// Listing 54.26: do several versions of the finished program do the same?
using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
if (args is not [var root, var input, var name])
{
    Console.Error.WriteLine("arguments: <folder with one folder per variant> <file with the lines to type> <name of the program>");
    return 1;
}
await using LocalServer server = StandIn.Start(latency: TimeSpan.FromMilliseconds(100));
string data = Path.GetFullPath("listing-54-26-files");                         // created here, and deleted at the end
string[]? expected = null;
int differences = 0;
foreach (DirectoryInfo variant in new DirectoryInfo(root).GetDirectories().OrderBy(folder => folder.Name, StringComparer.Ordinal))
{
    string program = Path.Combine(variant.FullName, OperatingSystem.IsWindows() ? name + ".exe" : name);
    string folder = Path.Combine(data, variant.Name);
    // One worker, so that the answers come in the same order each time
    string[] settings = [$"--Folder={folder}", $"--Service:Address={server.Address}", "--Service:SecondsBetween=0.01", "--Service:Workers=1"];

    List<string> lines =
    [
        "a session", .. await RunAsync(program, settings, await File.ReadAllTextAsync(input)),
        "the next start", .. await RunAsync(program, settings, "popular\nmember 1\n"),
        "wrong settings", .. await RunAsync(program, [.. settings, "--Policy:BookDays=0", "--Policy:AdultLimit=five"], ""),
        "the log", .. File.ReadLines(Directory.GetFiles(folder, "*.log").Single()).Select(line => line[21..]),      // without the time
    ];
    await File.AppendAllTextAsync(Path.Combine(folder, "events.jsonl"), "half a li\n");
    lines = [.. lines, "a damaged file", .. await RunAsync(program, settings, "")];

    expected ??= [.. lines];
    Console.WriteLine($"{variant.Name}: {lines.Count} lines, {(lines.SequenceEqual(expected) ? "the same as the first one" : "DIFFERENT")}");
    foreach ((string before, string now) in expected.Zip(lines).Where(pair => pair.First != pair.Second).Take(3))
    {
        differences++;
        Console.WriteLine($"  - {before}\n  + {now}");
    }
}
Directory.Delete(data, recursive: true);
return differences == 0 ? 0 : 1;

static async Task<string[]> RunAsync(string program, string[] arguments, string input)
{
    using Process process = Process.Start(new ProcessStartInfo(program, arguments)
    {
        RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
        StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
    })!;
    Task<string> output = process.StandardOutput.ReadToEndAsync(), errors = process.StandardError.ReadToEndAsync();      // both at once, or a full pipe stops the program
    await process.StandardInput.WriteAsync(input);
    process.StandardInput.Close();
    await process.WaitForExitAsync();
    return [.. (await output + await errors).Split('\n').Select(line => line.TrimEnd('\r')), $"exit code {process.ExitCode}"];
}
