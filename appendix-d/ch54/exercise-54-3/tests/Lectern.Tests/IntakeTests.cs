using System.Collections.Concurrent;
using Lectern.App;
using Lectern.Services;
using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class IntakeTests
{
    private static readonly Ean kim = Number("9780141183633"), paradise = Number("9780140424393");
    private static readonly Book kimBook = new(kim, "Kim", 1901, "Rudyard Kipling", 368), paradiseBook = new(paradise, "Paradise Lost", 1667, "John Milton", 512);

    private readonly Story story = new();
    private readonly Source source = new();

    [Fact]
    public async Task A_known_title_does_not_need_the_service()
    {
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 2);
        Arrived arrived = Assert.IsType<Arrived>(await intake.ScanAsync(DuneNumber));
        Assert.Equal([new CopyAdded(new CopyId(5), DuneNumber)], arrived.Events);
        Assert.Empty(source.Questions);
    }

    [Fact]
    public async Task A_slow_answer_does_not_hold_up_the_others()
    {
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 2);
        Assert.Null(await intake.ScanAsync(kim));
        Assert.Null(await intake.ScanAsync(paradise));
        source.Answer(paradise, paradiseBook);                                  // the second one is faster
        News first = await intake.News.ReadAsync(TestContext.Current.CancellationToken);
        Assert.Equal(paradise, first.Ean);

        Assert.IsType<Accepted>((await front.AskAsync(desk => desk.Handle(new Lend(Dune1, Ana)))).Value);      // the desk has not waited either
        source.Answer(kim, kimBook);
        News second = await intake.News.ReadAsync(TestContext.Current.CancellationToken);
        Assert.Equal([new TitleAdded(kimBook), new CopyAdded(new CopyId(6), kim)], Assert.IsType<Arrived>(second.Outcome.Value).Events);
    }

    [Fact]
    public async Task Two_copies_of_a_new_title_are_one_title()
    {
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 2);
        await intake.ScanAsync(kim);
        await intake.ScanAsync(kim);
        source.Answer(kim, kimBook);
        await intake.News.ReadAsync(TestContext.Current.CancellationToken);
        await intake.News.ReadAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, story.Library.CopiesOf(kim).Count());
        Assert.Single(story.Store.Entries.SelectMany(entry => entry.Events).OfType<TitleAdded>(), added => added.Title.Ean == kim);
    }

    // Whenever the program is closed, every scan gets exactly one answer.
    [Theory]
    [InlineData(1), InlineData(2), InlineData(3)]
    public async Task No_scan_is_forgotten(int seed)
    {
        var random = new Random(seed);
        Ean[] numbers = [.. Enumerable.Range(0, 200).Select(i => WithCheckDigit($"978{i:000000000}"))];
        source.Always = async (ean, token) =>
        {
            int kind = Math.Abs(ean.Digits[11] - '0');
            await Task.Delay(kind % 3, token);
            return kind switch { < 6 => new Book(ean, "A book", 2000, "Somebody", 100), < 8 => new NotKnown(), _ => new NoAnswer("busy") };
        };
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 8);
        foreach (Ean number in numbers)
        {
            Assert.Null(await intake.ScanAsync(number));
        }
        await Task.Delay(random.Next(1, 40), TestContext.Current.CancellationToken);
        await intake.StopAsync();

        var news = new List<News>();
        await foreach (News item in intake.News.ReadAllAsync(TestContext.Current.CancellationToken))
        {
            news.Add(item);
        }
        Assert.Equal(numbers.OrderBy(ean => ean.Digits), news.Select(item => item.Ean).OrderBy(ean => ean.Digits));
        Assert.Equal(news.Count(item => item.Outcome is Arrived), story.Library.Copies.Count - 4);
    }

    [Fact]
    public async Task A_full_disk_ends_everything()
    {
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 4);
        await intake.ScanAsync(kim);
        story.Store.IsFull = true;
        source.Answer(kim, kimBook);
        await Assert.ThrowsAsync<IOException>(async () => await intake.News.WaitToReadAsync(TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<IOException>(() => intake.ScanAsync(DuneNumber));
        await Assert.ThrowsAsync<IOException>(intake.StopAsync);
    }

    [Fact]
    public async Task A_full_disk_also_ends_the_waiting_for_a_place()
    {
        var asked = new TaskCompletionSource();
        var answer = new TaskCompletionSource<Lookup>();
        source.Always = (ean, token) => { asked.TrySetResult(); return answer.Task; };
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 1);
        await intake.ScanAsync(kim);
        await asked.Task;                                                       // the only worker has this one, and the channel is empty
        for (int i = 0; i < 500; i++)
        {
            await intake.ScanAsync(kim);
        }
        Task<Arrived?> noPlace = intake.ScanAsync(kim);                         // the channel is full
        await front.AskAsync(desk => true);                                     // the desk has already served this scan
        story.Store.IsFull = true;
        answer.SetResult(kimBook);
        await Assert.ThrowsAsync<IOException>(() => noPlace);
    }

    [Fact]
    public async Task The_conversation_tells_what_was_not_finished()
    {
        source.Always = async (ean, token) => { await Task.Delay(Timeout.Infinite, token); return new NotKnown(); };
        var output = new StringWriter { NewLine = "\n" };
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 1);
        await new Conversation(front, intake, new StringReader("9780141183633\nlend 1 to 1\n9780140424393\nexit"), output, echo: false).RunAsync();
        Assert.Equal(
            """
            2027-03-01, 3 titles, 3 members. 'help' shows what can be typed.
            >   9780141183633 is a new title. The service is asked, open questions: 1
            >   Ana Radu has #1 Dune until 2027-03-22
            >   9780140424393 is a new title. The service is asked, open questions: 2
            > 
              9780141183633: no answer, the program was closed. It will be asked again at the next start
              9780140424393: no answer, the program was closed. It will be asked again at the next start

            """.ReplaceLineEndings("\n"), output.ToString());
    }

    [Fact]
    public async Task A_copy_that_is_there_at_once_does_not_hide_an_open_question()
    {
        using var asked = new ManualResetEventSlim();
        source.Always = async (ean, token) => { asked.Set(); await Task.Delay(Timeout.Infinite, token); return new NotKnown(); };
        var lines = new Queue<string>(["9780141183633", "add book 9780141183633; Kim; 1901; Rudyard Kipling; 368", "9780141183633", "exit"]);
        var typist = new Typist(() =>
        {
            if (lines.Count == 3)
            {
                asked.Wait(TestContext.Current.CancellationToken);              // the title is typed only when the question is on its way
            }
            return lines.Dequeue();
        });
        var output = new StringWriter { NewLine = "\n" };
        await using var front = new FrontDesk(story.Desk);
        await using var intake = new Intake(front, source, workers: 1);
        await new Conversation(front, intake, typist, output, echo: false).RunAsync();
        Assert.EndsWith("9780141183633: no answer, the program was closed. It will be asked again at the next start\n", output.ToString());
    }

    private static Ean Number(string digits) => (Ean)Ean.Parse(digits).Value!;

    private static Ean WithCheckDigit(string digits) =>
        Number($"{digits}{(10 - (digits.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum() % 10)) % 10}");

    // Somebody at the keyboard who can wait for something.
    private sealed class Typist(Func<string> next) : TextReader
    {
        public override string ReadLine() => next();
    }

    // A service that answers when the test says so.
    private sealed class Source : ITitleSource
    {
        private readonly ConcurrentDictionary<Ean, TaskCompletionSource<Lookup>> answers = [];

        public ConcurrentQueue<Ean> Questions { get; } = [];
        public Func<Ean, CancellationToken, Task<Lookup>>? Always { get; set; }

        public void Answer(Ean ean, Lookup answer) => For(ean).SetResult(answer);

        public Task<Lookup> FindAsync(Ean ean, CancellationToken token)
        {
            Questions.Enqueue(ean);
            return Always is null ? For(ean).Task.WaitAsync(token) : Always(ean, token);
        }

        private TaskCompletionSource<Lookup> For(Ean ean) =>
            answers.GetOrAdd(ean, _ => new TaskCompletionSource<Lookup>(TaskCreationOptions.RunContinuationsAsynchronously));
    }
}
