using System.Globalization;
using System.Text;
using Lectern;
using Lectern.App;
using Lectern.Services;
using Lectern.Storage;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string folder = args is [var given, ..] ? given : "lectern-data";
Uri address = new(args is [_, var other] ? other : "https://openlibrary.org/");
try
{
    Directory.CreateDirectory(folder);
    Result<EventFile> opened = EventFile.Open(Path.Combine(folder, "events.jsonl"));
    if (opened is not EventFile file)
    {
        return Refuse((Problem)opened.Value!);
    }
    using (file)
    {
        return Desk.Open(file, new Rulebook(new Policy()), TimeProvider.System) switch
        {
            Desk desk => await WorkAsync(desk, address),
            Problem problem => Refuse(problem),
        };
    }
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException)      // in use by another program, or protected
{
    return Refuse(new Problem(e.Message));
}

static async Task<int> WorkAsync(Desk desk, Uri address)
{
    using var network = new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) };
    var source = OpenLibrary.Create(network, TimeProvider.System, address, TimeSpan.FromSeconds(1));
    try
    {
        await using var front = new FrontDesk(desk);                            // from here on, only the front desk uses the desk
        await using var intake = new Intake(front, source, workers: 4);
        await new Conversation(front, intake, Console.In, Console.Out, echo: Console.IsInputRedirected).RunAsync();
        return 0;
    }
    catch (IOException e)                                                       // it could not be written, so it has not happened
    {
        Console.Error.WriteLine($"Lectern stops. What was not confirmed was not carried out: {e.Message}");
        return 3;
    }
}

static int Refuse(Problem problem)
{
    Console.Error.WriteLine($"Lectern does not start: {problem.Message}");
    return 2;
}
