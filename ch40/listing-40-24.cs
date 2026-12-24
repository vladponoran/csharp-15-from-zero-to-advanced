// Listing 40.24: a test that hopes, and a test that decides
using System.Threading.Channels;

const int Rounds = 100;
int hoping = 0, deciding = 0;
for (int round = 0; round < Rounds; round++)
{
    hoping += await PassesAsync(HopesAsync) ? 1 : 0;
    deciding += await PassesAsync(DecidesAsync) ? 1 : 0;
}
Console.WriteLine($"the test that hopes always passes:   {hoping == Rounds}");
Console.WriteLine($"the test that decides always passes: {deciding == Rounds}");

// "20 milliseconds are enough for a dish of 10"
static async Task HopesAsync()
{
    var served = new List<string>();
    var kitchen = new Kitchen(places: 1, dish => Task.Delay(10), served.Add);
    kitchen.TryOrder("soup");
    await Task.Delay(20);
    Check(served is ["soup"], "the soup is missing");
    await kitchen.CloseAsync();
}

// The test decides when a dish is ready, and waits for events, not for time
static async Task DecidesAsync()
{
    var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var served = new List<string>();
    var kitchen = new Kitchen(places: 1, dish => { started.TrySetResult(); return ready.Task; }, served.Add);

    Check(kitchen.TryOrder("soup"), "the first order must be accepted");
    await started.Task.WaitAsync(TimeSpan.FromSeconds(10));    // now the soup is certainly on the stove
    Check(kitchen.TryOrder("fish"), "there is one place in the line");
    Check(!kitchen.TryOrder("cake"), "the line is full");
    Check(served is [], "nothing can be ready yet");

    ready.SetResult();
    await kitchen.CloseAsync().WaitAsync(TimeSpan.FromSeconds(10));                // a limit only for the case of an error
    Check(served is ["soup", "fish"], $"served: {string.Join(" ", served)}");
}

static async Task<bool> PassesAsync(Func<Task> test)
{
    try
    {
        await test();
        return true;
    }
    catch (InvalidOperationException)
    {
        return false;
    }
}

static void Check(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

// The class under test: one cook, and a line with a limited number of places
sealed class Kitchen
{
    private readonly Channel<string> orders;
    private readonly Task cooking;

    public Kitchen(int places, Func<string, Task> cookAsync, Action<string> serve)
    {
        orders = Channel.CreateBounded<string>(places);
        cooking = WorkAsync(cookAsync, serve);
    }

    public bool TryOrder(string dish) => orders.Writer.TryWrite(dish);

    public Task CloseAsync()
    {
        orders.Writer.TryComplete();
        return cooking;
    }

    private async Task WorkAsync(Func<string, Task> cookAsync, Action<string> serve)
    {
        await foreach (string dish in orders.Reader.ReadAllAsync())
        {
            await cookAsync(dish);
            serve(dish);
        }
    }
}
