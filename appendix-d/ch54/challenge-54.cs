// Challenge 54: a second desk, on the same library
#:project ../../ch54/Lectern/src/Lectern.Core
#:project ../../ch54/Lectern/src/Lectern.Services
#:project ../../ch54/Lectern/src/Lectern.App
#:property PublishAot=false
using System.Net;
using System.Net.Sockets;
using System.Text;
using Lectern;
using Lectern.App;
using Lectern.Services;

Console.OutputEncoding = Encoding.UTF8;
Ean dune = (Ean)Ean.Parse("9780441013593").Value!;
var desk = (Desk)Desk.Open(new ListStore(), new Rulebook(new Policy()), new FixedClock()).Value!;
foreach (Command command in (Command[])[new AddTitle(new Book(dune, "Dune", 1965, "Frank Herbert", 412)), new AddCopy(dune),
    new Join("Ana Radu", MemberKind.Adult), new Join("Ion Pop", MemberKind.Adult)])
{
    desk.Handle(command);
}

await using var front = new FrontDesk(desk);                                   // one for all the desks
var source = new PlayedSource();                                               // the same: they share the pauses between two questions
await using var door = new Door(front, source);

// Two librarians, each with a connection of their own. They type in turns, so that the output is always the same.
using var upstairs = new Client("upstairs", door.Port);
using var downstairs = new Client("downstairs", door.Port);
await upstairs.SayAsync("lend 1 to 1");
await downstairs.SayAsync("lend 1 to 2");
await downstairs.SayAsync("9780141183633");
await upstairs.SayAsync("wait");
await downstairs.SayAsync("wait");
await upstairs.SayAsync("return 1");
await downstairs.SayAsync("lend 1 to 2");

// Every connection becomes a conversation. Only programs on this computer can come in.
public sealed class Door : IAsyncDisposable
{
    private readonly TcpListener listener = new(IPAddress.Loopback, 0);        // 0: any port that is free
    private readonly List<Task> conversations = [];
    private readonly Task welcoming;

    public Door(FrontDesk front, ITitleSource source)
    {
        listener.Start();
        welcoming = Task.Run(async () =>
        {
            while (true)
            {
                TcpClient guest = await listener.AcceptTcpClientAsync();
                conversations.Add(Task.Run(() => TalkAsync(guest, front, source)));
            }
        });
    }

    public int Port => ((IPEndPoint)listener.LocalEndpoint).Port;

    // Nobody new comes in, and whoever is here may finish.
    public async ValueTask DisposeAsync()
    {
        listener.Stop();
        await welcoming.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        await Task.WhenAll(conversations);
    }

    private static async Task TalkAsync(TcpClient guest, FrontDesk front, ITitleSource source)
    {
        using (guest)
        using (var input = new StreamReader(guest.GetStream()))
        using (var output = new StreamWriter(guest.GetStream()) { AutoFlush = true, NewLine = "\n" })
        {
            await using var intake = new Intake(front, source, workers: 2);     // its own, or the news would go to the wrong desk
            try
            {
                await new Conversation(front, intake, input, output, echo: false).RunAsync();
            }
            catch (IOException)
            {
                // the connection broke off: what was confirmed is stored, and the others go on
            }
        }
    }
}

// The other end: sends a line, and shows everything until the next "> ".
public sealed class Client : IDisposable
{
    private readonly string name;
    private readonly TcpClient connection;
    private readonly StreamReader input;

    public Client(string name, int port)
    {
        this.name = name;
        connection = new TcpClient("127.0.0.1", port);
        input = new StreamReader(connection.GetStream());
        Console.WriteLine($"{name}: {ReadToPrompt()}");
    }

    public async Task SayAsync(string line)
    {
        await connection.GetStream().WriteAsync(Encoding.UTF8.GetBytes(line + "\n"));
        Console.WriteLine($"{name}> {line}\n  {ReadToPrompt()}");
    }

    public void Dispose()
    {
        input.Dispose();
        connection.Dispose();
    }

    private string ReadToPrompt()
    {
        var text = new StringBuilder();
        while (!text.ToString().EndsWith("> ", StringComparison.Ordinal))
        {
            text.Append((char)input.Read());
        }
        return text.ToString(0, text.Length - 2).Trim();
    }
}

public sealed class PlayedSource : ITitleSource
{
    public async Task<Lookup> FindAsync(Ean ean, CancellationToken token)
    {
        await Task.Delay(300, token);
        return new Book(ean, "Kim", 1901, "Rudyard Kipling", 368);
    }
}

internal sealed class ListStore : IEventStore
{
    private readonly List<Entry> entries = [];
    public IReadOnlyList<Entry> Entries => entries;
    public void Append(Entry entry) => entries.Add(entry);
}

internal sealed class FixedClock : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(2027, 3, 1, 9, 0, 0, TimeSpan.Zero);
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
