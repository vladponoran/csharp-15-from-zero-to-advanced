using Microsoft.Extensions.Logging;

namespace Library;

// The conversation at the counter: one line in, one answer out. Knows neither files nor services.
public sealed partial class Counter(SavedDesk desk, Acquisitions acquisitions, LibraryClock clock, ILogger<Counter> logger, ManualClock? practiceClock = null)
{
    public async Task RunAsync(TextReader input, TextWriter output, bool echo, CancellationToken token = default)
    {
        while (true)
        {
            output.Write("> ");
            if (await input.ReadLineAsync(token) is not string line || line.Trim() == "exit")
            {
                output.WriteLine();
                return;
            }
            if (echo)
            {
                output.WriteLine(line);
            }
            string answer;
            try
            {
                answer = await AnswerAsync(line, token);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)      // the work goes on, and somebody will read the log
            {
                CommandFailed(e, line.Split(' ')[0]);
                answer = "? this did not work, please tell the office";
            }
            output.WriteLine(answer);
        }
    }

    private async Task<string> AnswerAsync(string line, CancellationToken token) => line.Split(' ', StringSplitOptions.RemoveEmptyEntries) switch
    {
        ["new", .. { Length: > 0 } numbers] => Describe(await acquisitions.RunAsync(numbers, clock.Today, token)),
        ["wait", var text] when practiceClock is not null && int.TryParse(text, out int days) && days is > 0 and < 1000 => Wait(practiceClock, days),
        _ => desk.Run(line),
    };

    private string Wait(ManualClock practice, int days)
    {
        practice.Advance(TimeSpan.FromDays(days));
        return $"it is {clock.Today:yyyy-MM-dd}";
    }

    private static string Describe(Result<AcquisitionReport> result) => result switch
    {
        AcquisitionReport report => string.Join('\n',
            [.. report.Added.Select(book => $"new: {book}, available from the next start on"),
             .. report.Problems.Select(problem => $"? {problem.Message}")]),
        Problem(var message) => $"? {message}",
    };

    [LoggerMessage(EventId = 201, Level = LogLevel.Error, Message = "The command {Verb} has failed")]
    private partial void CommandFailed(Exception e, string verb);
}
