// Listing 46.7: what the garbage collector says about itself
using System.Globalization;
using System.Runtime;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.WriteLine($"server mode: {GCSettings.IsServerGC}, in the background: {GCSettings.LatencyMode == GCLatencyMode.Interactive}");

byte[][] pictures = [.. Enumerable.Range(0, 20).Select(_ => new byte[1_000_000])];
foreach (byte[] picture in pictures)
{
    Array.Fill(picture, (byte)255);                            // only what is used occupies main memory
}
Point[] points = new Point[1_000];
GC.Collect();                                                  // so that there are fresh numbers

GCMemoryInfo info = GC.GetGCMemoryInfo();
string[] names = ["generation 0", "generation 1", "generation 2", "large objects", "pinned objects"];
for (int i = 0; i < names.Length; i++)
{
    Console.WriteLine($"{names[i],-15} {info.GenerationInfo[i].SizeAfterBytes,12:N0} bytes");
}
Console.WriteLine($"{"the heap",-15} {info.HeapSizeBytes,12:N0} bytes, reserved from the system: {info.TotalCommittedBytes:N0}");
Console.WriteLine($"{"the process",-15} {Environment.WorkingSet,12:N0} bytes of main memory");
Console.WriteLine($"{"allocated",-15} {GC.GetTotalAllocatedBytes(),12:N0} bytes since the start");
Console.WriteLine($"available to the program: {info.TotalAvailableMemoryBytes / 1024.0 / 1024 / 1024:F1} GB");
GC.KeepAlive(pictures);
GC.KeepAlive(points);

struct Point { public int X { get; set; } public int Y { get; set; } }
