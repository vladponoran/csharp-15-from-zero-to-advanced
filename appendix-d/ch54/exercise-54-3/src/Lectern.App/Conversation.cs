using Lectern.Services;

namespace Lectern.App;

// The conversation at the desk: a line comes in, and a few lines go out. In between, there is news about the books that were scanned.
public sealed class Conversation(FrontDesk desk, Intake intake, TextReader input, TextWriter output, bool echo, OpenScans? scans = null)
{
    private readonly List<Ean> open = [];                                       // scanned, and not in the news yet. Only this flow uses the list
    private readonly List<Ean> later = [];                                      // without an answer: for the next start

    public async Task RunAsync()
    {
        output.WriteLine(await desk.AskAsync(desk => Texts.Greet(desk)));
        later.AddRange(scans?.Load() ?? []);
        foreach (Ean ean in later.ToArray())
        {
            await ScanAsync(ean);                                               // for a moment, it stands in both lists: rather twice than not at all
            later.Remove(ean);
        }
        scans?.Save([.. open, .. later]);
        while (true)
        {
            while (intake.News.TryRead(out News? news))                         // what has arrived while somebody was typing
            {
                await ReceiveAsync(news);
            }
            output.Write("> ");
            if (input.ReadLine() is not string line || line.Trim() == "exit")   // this thread has nothing else to do, so it may wait
            {
                output.WriteLine();
                break;
            }
            if (echo)
            {
                output.WriteLine(line);                                         // otherwise, only the answers would be visible
            }
            switch (Requests.Parse(line))
            {
                case Scan(var ean):
                    await ScanAsync(ean);
                    break;
                case Wait:
                    await WaitAsync();
                    break;
                case var request:
                    Show(await desk.AskAsync(desk => Texts.Answer(desk, request).ToArray()));
                    break;
            }
        }
        await intake.StopAsync();
        await WaitAsync();                                                      // now, everything that is still open gets its news at once
    }

    private async Task ScanAsync(Ean ean)
    {
        if (await intake.ScanAsync(ean) is Arrived arrived)
        {
            await TellAsync(new News(ean, arrived));                             // there was no question, so nothing is removed from the list
            return;
        }
        open.Add(ean);
        scans?.Save([.. open, .. later]);
        Show([$"{ean} is a new title. The service is asked, open questions: {open.Count}"]);
    }

    private async Task WaitAsync()
    {
        while (open.Count > 0 && await intake.News.WaitToReadAsync())
        {
            while (intake.News.TryRead(out News? news))
            {
                await ReceiveAsync(news);
            }
        }
    }

    private async Task ReceiveAsync(News news)
    {
        await TellAsync(news);
        open.Remove(news.Ean);
        if (news.Outcome is NoAnswer)
        {
            later.Add(news.Ean);
        }
        scans?.Save([.. open, .. later]);                                       // last of all: rather asked twice than forgotten
    }

    private async Task TellAsync(News news) => Show(await desk.AskAsync(desk => Texts.Tell(news, desk.Library).ToArray()));

    private void Show(IEnumerable<string> texts)
    {
        foreach (string text in texts)
        {
            output.WriteLine($"  {text}");
        }
    }
}
