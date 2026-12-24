// Listing 40.16: what the compiler says about channels
using System.Threading.Channels;

Channel<int> channel = Channel.CreateBounded<int>(3);

channel.Writer.WriteAsync(1);                                  // the task is thrown away
channel.Reader.TryWrite(2);                                    // the wrong end
channel.Writer = Channel.CreateUnbounded<int>().Writer;        // an end cannot be exchanged

await foreach (int n in channel)                               // the channel itself is not a sequence
{
}
foreach (int n in channel.Reader.ReadAllAsync())               // the await is missing
{
}

using Channel<int> closed = Channel.CreateUnbounded<int>();    // Complete ends a channel, not Dispose
var made = new Channel<int>();                                 // made by the methods of the class Channel
var guessed = Channel.CreateBounded(5);                        // 5 is the capacity, and says nothing about T
ChannelReader<object> wider = Channel.CreateUnbounded<string>().Reader;                          // no variance
