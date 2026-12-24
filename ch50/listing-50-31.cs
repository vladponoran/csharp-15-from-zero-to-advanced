#:package Microsoft.Extensions.Logging.Console@11.0.1
// Listing 50.31: an exception and two scopes, as a text and as JSON
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

Order(builder => builder.AddSimpleConsole(options => options.IncludeScopes = true));
Order(builder => builder.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.JsonWriterOptions = new JsonWriterOptions { Indented = true };
}));

static void Order(Action<ILoggingBuilder> output)
{
    using ILoggerFactory factory = LoggerFactory.Create(output);
    ILogger logger = factory.CreateLogger("Reading.Orders");
    using (logger.BeginScope("order {OrderId}", 17))
    using (logger.BeginScope("{Reader}", "Ana"))
    {
        try
        {
            throw new IOException("the connection broke off");
        }
        catch (IOException e)
        {
            logger.LogError(e, "Could not send {Title}", "Dune");             // the exception comes first, and is not part of the template
        }
    }
}
