// Exercise 18.4: a logger interface with default methods
ILogger[] loggers = [new ConsoleLogger(), new MemoryLogger(3)];

foreach (ILogger logger in loggers)
{
    logger.Info("starting");
    logger.Warn("disk almost full");
    logger.Error("cannot save");
}

MemoryLogger memory = (MemoryLogger)loggers[1];
Console.WriteLine($"memory logger kept {memory.Count} lines:");
foreach (string line in memory.Lines())
{
    Console.WriteLine($"  {line}");
}
// memory.Info("x");                            // error CS1061: Info is not a member of MemoryLogger

interface ILogger
{
    void Write(string message);

    string Prefix => "";
    void Info(string message) => Write($"{Prefix}INFO  {message}");
    void Warn(string message) => Write($"{Prefix}WARN  {message}");
    void Error(string message) => Write($"{Prefix}ERROR {message}");
}

class ConsoleLogger : ILogger
{
    public string Prefix => "[console] ";
    public void Write(string message) => Console.WriteLine(message);
}

class MemoryLogger(int capacity) : ILogger
{
    private readonly string[] lines = new string[capacity];

    public int Count { get; private set; }

    public void Write(string message)
    {
        if (Count < lines.Length)
        {
            lines[Count++] = message;
        }
    }

    public void Warn(string message) => Write($"WARN  {message.ToUpperInvariant()}");   // replaces the default

    public string[] Lines() => lines[..Count];
}
