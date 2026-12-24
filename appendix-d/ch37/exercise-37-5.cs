// Exercise 37.5: blocking and forgetful code, repaired
var store = new OrderStore();

int total = await TotalAsync(store, [3, 1, 2]);                // was: Total(...), with .Result in a loop
Console.WriteLine($"total: {total}");

await SaveAllAsync(store, [3, 1, 2]);                          // was: ids.ForEach(async id => ...)
Console.WriteLine($"saved: {string.Join(" ", store.Saved.Order())}");

try
{
    await SaveAllAsync(store, [4, -1]);                        // was: async void, and the process ended
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"caught: {e.ParamName}");
}

static async Task<int> TotalAsync(OrderStore store, int[] ids)
{
    int[] amounts = await Task.WhenAll(ids.Select(store.AmountAsync));
    return amounts.Sum();
}

static async Task SaveAllAsync(OrderStore store, int[] ids)
{
    foreach (int id in ids)                                    // one after another: Saved is an ordinary list
    {
        await store.SaveAsync(id);
    }
}

class OrderStore
{
    public List<int> Saved { get; } = [];

    public async Task<int> AmountAsync(int id)
    {
        await Task.Delay(30);
        return id * 10;
    }

    public async Task SaveAsync(int id)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(id);
        await Task.Delay(10);
        Saved.Add(id);
    }
}
