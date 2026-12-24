using System.Globalization;
using System.Text;
using Lectern;
using Lectern.App;
using Lectern.Storage;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string folder = args is [var given] ? given : "lectern-data";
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
            Desk desk => Work(desk),
            Problem problem => Refuse(problem),
        };
    }
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException)      // in use by another program, or protected
{
    return Refuse(new Problem(e.Message));
}

static int Work(Desk desk)
{
    Console.WriteLine($"{desk.Today:yyyy-MM-dd}, {desk.Library.Titles.Count} titles, {desk.Library.Members.Count} members. 'help' shows what can be typed.");
    while (true)
    {
        Console.Write("> ");
        if (Console.ReadLine() is not string line || line.Trim() == "exit")
        {
            Console.WriteLine();
            return 0;
        }
        if (Console.IsInputRedirected)
        {
            Console.WriteLine(line);                                            // otherwise, only the answers would be visible
        }
        try
        {
            foreach (string text in Texts.Answer(desk, Requests.Parse(line)))
            {
                Console.WriteLine($"  {text}");
            }
        }
        catch (IOException e)                                                   // it could not be written, so it has not happened
        {
            Console.Error.WriteLine($"Lectern stops. The last line was not carried out: {e.Message}");
            return 3;
        }
    }
}

static int Refuse(Problem problem)
{
    Console.Error.WriteLine($"Lectern does not start: {problem.Message}");
    return 2;
}
