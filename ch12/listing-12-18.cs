// Listing 12.18: debugging helpers: Debug, Trace, assertions and conditional compilation
using System.Diagnostics;

Debug.WriteLine("1. Debug.WriteLine: goes to the debugger's output, not to the console");
Console.WriteLine($"Debugger attached: {Debugger.IsAttached}");

#if DEBUG
Console.WriteLine("This is a Debug build: DEBUG is defined");
#else
Console.WriteLine("This is a Release build: DEBUG is not defined");
#endif

Trace.Listeners.Add(new ConsoleTraceListener());    // send Debug and Trace output to the console too
Debug.WriteLine("2. Debug.WriteLine after adding a console listener");
Trace.WriteLine("3. Trace.WriteLine: also compiled into Release builds");
Debug.Indent();
Debug.WriteLine("4. indented output");
Debug.Unindent();
Trace.TraceInformation("5. TraceInformation, TraceWarning and TraceError add a prefix");
Trace.TraceWarning("6. the disk is almost full");
Trace.TraceError("7. the settings file is missing");

int[] readings = [12, 15, 9];
int max = readings[0];
foreach (int r in readings)
{
    max = Math.Max(max, r);
}
Debug.Assert(max >= readings[0], "The maximum cannot be below the first reading.");
Console.WriteLine($"max = {max}; the assertion held, so nothing was reported");

Console.WriteLine("Current call stack:");
Console.WriteLine(new StackTrace().ToString().TrimEnd());
