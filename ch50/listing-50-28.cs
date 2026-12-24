#:package Microsoft.Extensions.Logging.Console@11.0.1
// Listing 50.28: six levels, two categories
using Microsoft.Extensions.Logging;

using ILoggerFactory factory = LoggerFactory.Create(builder => builder
    .SetMinimumLevel(LogLevel.Debug)
    .AddSimpleConsole(options => options.SingleLine = true));

ILogger logger = factory.CreateLogger("Reading.Program");
logger.LogTrace("the value of i is 3");
logger.LogDebug("asking the cache first");
logger.LogInformation("Dune was lent to Ana");
logger.LogWarning("the service was too slow, trying again");
logger.LogError("the order for Emma could not be sent");
logger.LogCritical("the disk is full");

new Desk(factory.CreateLogger<Desk>()).Open();

public sealed class Desk(ILogger<Desk> logger)
{
    public void Open() => logger.LogInformation(new EventId(12, "Opened"), "the desk is open");
}
