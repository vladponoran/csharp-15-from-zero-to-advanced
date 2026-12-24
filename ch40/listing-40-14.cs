// Listing 40.14: a channel that delivers the most urgent element first
using System.Threading.Channels;

var options = new UnboundedPrioritizedChannelOptions<Request>
{
    Comparer = Comparer<Request>.Create((a, b) => (a.Priority, a.Number).CompareTo((b.Priority, b.Number))),
};
Channel<Request> desk = Channel.CreateUnboundedPrioritized(options);

int number = 0;
foreach (var (text, priority) in new[] { ("sort the magazines", 3), ("a reader is waiting", 1), ("print the reminders", 2), ("the phone is ringing", 1) })
{
    desk.Writer.TryWrite(new Request(priority, ++number, text));
}
Request first = await desk.Reader.ReadAsync();
Console.WriteLine($"{first.Priority}  {first.Text}");
desk.Writer.TryWrite(new Request(1, ++number, "the alarm goes off"));   // overtakes everything less urgent
desk.Writer.Complete();
await foreach (Request request in desk.Reader.ReadAllAsync())
{
    Console.WriteLine($"{request.Priority}  {request.Text}");
}

record Request(int Priority, int Number, string Text);          // smaller number: more urgent
