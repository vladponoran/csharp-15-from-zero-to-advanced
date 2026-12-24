#:package xunit.v3@4.0.4
#:package Microsoft.Extensions.Diagnostics.Testing@11.1.0
#:property UseMicrosoftTestingPlatformRunner=true
// Listing 50.34: does somebody learn about it?
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

public class SenderTests
{
    private readonly FakeLogger<Sender> logger = new();

    [Fact]
    public void A_failure_is_an_error_with_the_title()
    {
        var sender = new Sender(_ => throw new IOException("no connection"), logger);

        Assert.False(sender.Send("Dune"));

        FakeLogRecord entry = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.Equal("Dune", entry.GetStructuredStateValue("Title"));         // the value, not the sentence
        Assert.IsType<IOException>(entry.Exception);
    }

    [Fact]
    public void Success_is_silent()
    {
        Assert.True(new Sender(_ => { }, logger).Send("Dune"));
        Assert.Equal(0, logger.Collector.Count);
    }
}

public sealed class Sender(Action<string> network, ILogger<Sender> logger)
{
    public bool Send(string title)
    {
        try
        {
            network(title);
            return true;
        }
        catch (IOException e)
        {
            logger.LogError(e, "Could not send {Title}", title);
            return false;
        }
    }
}
