// Listing 51.15: how large is it, how quickly does it start, and how much memory does it need?
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args is not [var root, var name, .. var arguments])
{
    Console.WriteLine("arguments: <folder with one folder per variant> <name of the program> [its own arguments]");
    return;
}
Console.WriteLine($"{"variant",-24} {"files",5} {"MB",6} {"start, ms",9} {"memory, MB",10}");
foreach (DirectoryInfo folder in new DirectoryInfo(root).GetDirectories().OrderBy(folder => folder.Name, StringComparer.Ordinal))
{
    FileInfo[] files = [.. folder.GetFiles("*", SearchOption.AllDirectories).Where(file => file.Extension != ".pdb")];
    string program = Path.Combine(folder.FullName, OperatingSystem.IsWindows() ? name + ".exe" : name);
    long memory = Run(program, arguments, watchMemory: true).Memory;            // this start reads everything from the disk, so its time does not count
    double[] starts = [.. Enumerable.Range(0, 15).Select(_ => Run(program, arguments).Milliseconds).Order()];
    Console.WriteLine($"{folder.Name,-24} {files.Length,5} {files.Sum(file => file.Length) / 1e6,6:0.0} {starts[starts.Length / 2],9:0} {memory / 1e6,10:0}");
}

static (double Milliseconds, long Memory) Run(string program, string[] arguments, bool watchMemory = false)
{
    long begin = Stopwatch.GetTimestamp();
    using Process process = Process.Start(new ProcessStartInfo(program, arguments) { RedirectStandardInput = true, RedirectStandardOutput = true })!;
    process.StandardInput.Close();                                             // nobody is going to type anything
    long memory = 0;
    while (watchMemory && !process.WaitForExit(1))
    {
        try
        {
            process.Refresh();
            memory = Math.Max(memory, process.PeakWorkingSet64);
        }
        catch (InvalidOperationException)
        {
            break;                                                             // it ended in this very moment
        }
    }
    process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    double milliseconds = Stopwatch.GetElapsedTime(begin).TotalMilliseconds;
    return process.ExitCode == 0 ? (milliseconds, memory) : throw new InvalidOperationException($"{program} ended with code {process.ExitCode}");
}
