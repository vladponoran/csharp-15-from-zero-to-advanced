// Listing 40.8: what a full channel does with one element more
using System.Threading.Channels;

BoundedChannelFullMode[] modes =
[
    BoundedChannelFullMode.Wait, BoundedChannelFullMode.DropWrite, BoundedChannelFullMode.DropNewest, BoundedChannelFullMode.DropOldest,
];
foreach (BoundedChannelFullMode mode in modes)
{
    var dropped = new List<int>();
    var options = new BoundedChannelOptions(capacity: 3) { FullMode = mode };
    Channel<int> channel = Channel.CreateBounded<int>(options, itemDropped: dropped.Add);

    var answers = new List<string>();
    for (int n = 1; n <= 5; n++)
    {
        answers.Add(channel.Writer.TryWrite(n) ? "yes" : "no");
    }
    channel.Writer.Complete();
    List<int> kept = await channel.Reader.ReadAllAsync().ToListAsync();
    string lost = dropped is [] ? "-" : string.Join(" ", dropped);
    Console.WriteLine($"{mode,-10} TryWrite 1 to 5: {string.Join(" ", answers),-19} kept: {string.Join(" ", kept)}   dropped: {lost}");
}
