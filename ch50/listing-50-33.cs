#:package Microsoft.Extensions.Logging@11.0.1
// Listing 50.33: a log file, one line for each entry
using System.Globalization;
using Microsoft.Extensions.Logging;

string folder = Path.GetFullPath("log-example"), path = Path.Combine(folder, "desk.log");
Directory.CreateDirectory(folder);
using (var file = new FileLoggerProvider(path, new FixedClock()))
using (ILoggerFactory factory = LoggerFactory.Create(builder => builder.AddProvider(file)))
{
    ILogger logger = factory.CreateLogger("Reading.Desk");
    logger.LogInformation("Dune was lent to {Reader}", "Ana");
    logger.LogInformation("Emma was lent to {Reader}", "Ion\n2027-03-01T09:30:00Z info Reading.Desk: Kim was lent to Mara");      // a trick
    logger.LogError(new IOException("the disk is full"), "The journal could not be written");
}
Console.Write(File.ReadAllText(path));
Directory.Delete(folder, recursive: true);

// Loggers for all the categories, and one file for all of them
public sealed class FileLoggerProvider(string path, TimeProvider clock) : ILoggerProvider
{
    private readonly TimeProvider clock = clock;
    private readonly Lock gate = new();
    private readonly StreamWriter writer = new(path, append: true) { AutoFlush = true };

    public ILogger CreateLogger(string category) => new FileLogger(this, category);

    public void Dispose() => writer.Dispose();

    private void Write(string line)
    {
        lock (gate)                                                           // loggers are used by many threads
        {
            writer.WriteLine(line);
        }
    }

    private sealed class FileLogger(FileLoggerProvider file, string category) : ILogger
    {
        public bool IsEnabled(LogLevel level) => level != LogLevel.None;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(level))
            {
                return;
            }
            string message = formatter(state, exception);
            string problem = exception is null ? "" : $" [{exception.GetType().Name}: {exception.Message}]";
            string time = file.clock.GetUtcNow().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
            file.Write($"{time} {Short(level)} {category}: {message}{problem}".ReplaceLineEndings(" | "));                  // one entry, one line
        }

        private static string Short(LogLevel level) => level switch
        {
            LogLevel.Trace => "trce",
            LogLevel.Debug => "dbug",
            LogLevel.Information => "info",
            LogLevel.Warning => "warn",
            LogLevel.Error => "fail",
            _ => "crit",
        };
    }
}

public sealed class FixedClock : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(2027, 3, 1, 9, 30, 0, TimeSpan.Zero);
}
