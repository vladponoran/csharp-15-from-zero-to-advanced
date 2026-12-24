// Listing 40.4: a first channel
using System.Threading.Channels;

Channel<string> channel = Channel.CreateUnbounded<string>();
Task unpacking = UnpackAsync(channel.Writer);
Task shelving = ShelveAsync(channel.Reader);
await Task.WhenAll(unpacking, shelving);
Console.WriteLine("both flows have ended");

static async Task UnpackAsync(ChannelWriter<string> writer)
{
    foreach (string title in new[] { "Dune", "Emma", "Kim" })
    {
        await Task.Delay(50);                                  // opens a box
        await writer.WriteAsync(title);
    }
    await Task.Delay(50);
    Console.WriteLine("the last box is empty");
    writer.Complete();                                         // nothing more will come
}

static async Task ShelveAsync(ChannelReader<string> reader)
{
    await foreach (string title in reader.ReadAllAsync())      // waits without a thread, ends after Complete
    {
        Console.WriteLine($"on the shelf: {title}");
    }
    Console.WriteLine("nothing more to do");
}
