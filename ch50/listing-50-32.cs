// Listing 50.32: messages that the compiler writes, and what a silent message costs
using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
ILogger logger = NullLogger.Instance;                                         // every level is switched off
string title = "Dune";
int copies = 1234;

Measure("interpolated string", () => logger.LogDebug($"{title}: {copies} copies"));
Measure("template", () => logger.LogDebug("{Title}: {Copies} copies", title, copies));
Measure("generated method", () => logger.CopiesCounted(title, copies));

static void Measure(string name, Action action)
{
    action();                                                                 // the first call may prepare something
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < 1000; i++)
    {
        action();
    }
    Console.WriteLine($"{name,-20} {(GC.GetAllocatedBytesForCurrentThread() - before) / 1000.0,5:0} bytes for each call");
}

internal static partial class Log
{
    [LoggerMessage(EventId = 7, Level = LogLevel.Debug, Message = "{Title}: {Copies} copies")]
    public static partial void CopiesCounted(this ILogger logger, string title, int copies);

    [LoggerMessage(EventId = 8, Level = LogLevel.Error, Message = "The order for {Title} could not be sent")]
    public static partial void OrderFailed(this ILogger logger, Exception e, string title);
}
