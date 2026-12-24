#:package Microsoft.Extensions.Logging.Console@11.0.1
// Exercise 50.4: a log that helps nobody
using Microsoft.Extensions.Logging;

using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddSimpleConsole(options => options.SingleLine = true));
var gateway = new Gateway(factory.CreateLogger<Gateway>());
gateway.Pay("Ana", "1111 2222 3333 4444", 12.5m);
try
{
    gateway.Pay("Ion", "5555 6666 7777 8888", -3m);
}
catch (ArgumentException)
{
}

public sealed class Gateway(ILogger<Gateway> logger)
{
    public void Pay(string name, string card, decimal amount)
    {
        logger.LogCritical("entering Pay");
        try
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
            logger.LogInformation($"{name} pays {amount} with card {card}");
        }
        catch (Exception e)
        {
            logger.LogInformation("error: " + e.Message);
            throw;
        }
    }
}
