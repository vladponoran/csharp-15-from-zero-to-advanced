// Listing 48.20: the system for which a program was built, and the system on which it runs
#:property TargetFrameworks=net11.0;net11.0-windows
#if WINDOWS
Console.WriteLine("compiled for Windows only: WINDOWS is defined");
#else
Console.WriteLine("compiled for every system: WINDOWS is not defined");
#endif
Console.WriteLine($"running on Windows: {OperatingSystem.IsWindows()}");
Console.WriteLine($"running on Windows 10 or later: {OperatingSystem.IsWindowsVersionAtLeast(10)}");
Console.WriteLine($"running on Linux: {OperatingSystem.IsLinux()}");
