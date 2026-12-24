// Listing 1.3: where is my program running?
using System.Runtime.InteropServices;

Console.WriteLine($"Runtime:      {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"OS:           {RuntimeInformation.OSDescription}");
Console.WriteLine($"Architecture: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"64-bit:       {Environment.Is64BitProcess}");
