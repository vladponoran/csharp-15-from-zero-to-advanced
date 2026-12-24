// Listing 48.21: the compiler warns about calls that do not work everywhere
using System.Runtime.Versioning;

Console.Beep(440, 200);                                 // CA1416

if (OperatingSystem.IsWindows())
{
    Console.Beep(440, 200);                             // fine: only reached on Windows
    Bell.Ring();
}
Bell.Ring();                                            // CA1416: the method below says where it works
Bell.RingOrWrite();

static class Bell
{
    [SupportedOSPlatform("windows")]
    public static void Ring() => Console.Beep(880, 200);   // fine: whoever calls it has to check

    public static void RingOrWrite()
    {
        if (!OperatingSystem.IsWindows())
        {
            Console.WriteLine("ding");
            return;
        }
        Console.Beep(880, 200);                         // fine after the return
    }
}
