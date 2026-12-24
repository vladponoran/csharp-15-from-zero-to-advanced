using System.Globalization;
using Microsoft.Extensions.Logging;

namespace Lectern.App;

// The provider of listing 50.33: one file for all the categories, one line for each entry.
public sealed class FileLog(string path, TimeProvider clock) : ILoggerProvider
{
    private readonly TimeProvider clock = clock;
    private readonly Lock gate = new();
    private readonly StreamWriter writer = new(path, append: true) { AutoFlush = true };

    public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);

    public void Dispose() => Try(writer.Dispose);

    private void Write(string line)
    {
        lock (gate)
        {
            Try(() => writer.WriteLine(line));
        }
    }

    // If the disk is full, a line of the log is lost. That is no reason to stop the work.
    private static void Try(Action action)
    {
        try
        {
            action();
        }
        catch (IOException)
        {
        }
    }

    private sealed class Logger(FileLog file, string category) : ILogger
    {
        public bool IsEnabled(LogLevel level) => level != LogLevel.None;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(level))
            {
                return;
            }
            string time = file.clock.GetUtcNow().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
            string problem = exception is null ? "" : $" [{exception}]";
            file.Write($"{time} {level,-11} {category} {id.Id}: {formatter(state, exception)}{problem}".ReplaceLineEndings(" | "));
        }
    }
}
