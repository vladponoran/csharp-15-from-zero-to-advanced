// Listing 50.29: what a logger receives
using System.Globalization;
using Microsoft.Extensions.Logging;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var logger = new ShowEverything();
string title = "Dune";
decimal fine = 1.5m;

logger.LogInformation("Fine for {Title}: {Fine:0.00}", title, fine);          // a template and its values
logger.LogInformation($"Fine for {title}: {fine:0.00}");                      // a finished text
logger.LogInformation("Fine for {Title}: {Fine:0.00}", fine, title);          // only the order counts
logger.LogInformation("Authors: {Authors}, year: {Year}", new[] { "Pratchett", "Gaiman" }, null);

// A logger that writes down everything it is told
public sealed class ShowEverything : ILogger
{
    public bool IsEnabled(LogLevel level) => true;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        Console.WriteLine(formatter(state, exception));
        foreach (var (name, value) in (IReadOnlyList<KeyValuePair<string, object?>>)state!)
        {
            Console.WriteLine($"    {name} = {value ?? "null"} ({value?.GetType().Name ?? "-"})");
        }
    }
}
