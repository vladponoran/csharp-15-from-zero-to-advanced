#:package Microsoft.Extensions.Logging.Console@11.0.1
// Exercise 50.4: a log that helps
using System.Globalization;
using Microsoft.Extensions.Logging;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
using ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddSimpleConsole());
ILogger logger = factory.CreateLogger("Shop");
var gateway = new Gateway(factory.CreateLogger<Gateway>());
foreach (var (order, card, amount) in ((int, string, decimal)[])[(17, "1111 2222 3333 4444", 12.5m), (18, "5555 6666 7777 8888", -3m)])
{
    try
    {
        gateway.Pay(order, card, amount);
    }
    catch (ArgumentException e)
    {
        logger.LogError(e, "Order {OrderId} was not paid", order);                 // whoever handles the exception writes it down, once
    }
}

public sealed partial class Gateway(ILogger<Gateway> logger)
{
    public void Pay(int order, string card, decimal amount)
    {
        Begun(order);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Paid(order, amount, card[^4..]);
    }

    [LoggerMessage(1, LogLevel.Debug, "Payment for order {OrderId} begins")]
    private partial void Begun(int orderId);

    [LoggerMessage(2, LogLevel.Information, "Order {OrderId}: {Amount} paid, card ending in {CardEnd}")]
    private partial void Paid(int orderId, decimal amount, string cardEnd);
}
