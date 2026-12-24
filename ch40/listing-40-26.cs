// Listing 40.26: every possible order of the steps, one after another on a single thread
Show("two flows, count++", Explorer.Run(() => new Shared(), Increment, Increment));
Show("three flows, count++", Explorer.Run(() => new Shared(), Increment, Increment, Increment));
Show("two flows, count++ as one step", Explorer.Run(() => new Shared(), IncrementAtOnce, IncrementAtOnce));

Console.WriteLine("two withdrawals of 80 from 100:");
foreach (var (order, state) in Explorer.Run(() => new Shared { Value = 100 }, Withdraw, Withdraw))
{
    Console.WriteLine($"  {order}: {state.Value,4}");
}

static void Show(string title, IEnumerable<(string Order, Shared State)> runs)
{
    var results = runs.CountBy(run => run.State.Value).OrderBy(r => r.Key).ToList();
    Console.WriteLine($"{title}: {results.Sum(r => r.Value)} orders, {string.Join(", ", results.Select(r => $"result {r.Key} in {r.Value}"))}");
}

// Each flow is an iterator: between two yields lies one step that nobody can interrupt
static IEnumerable<bool> Increment(Shared shared)
{
    int read = shared.Value;
    yield return true;
    shared.Value = read + 1;
}

static IEnumerable<bool> IncrementAtOnce(Shared shared)
{
    shared.Value++;
    yield break;
}

static IEnumerable<bool> Withdraw(Shared shared)
{
    bool enough = shared.Value >= 80;
    yield return true;
    if (enough)
    {
        shared.Value -= 80;
    }
}

class Shared
{
    public int Value;
}

static class Explorer
{
    // Yields the final state for every order; "ABBA" means that flow A took the first step and the last.
    public static IEnumerable<(string Order, TState State)> Run<TState>(Func<TState> create, params Func<TState, IEnumerable<bool>>[] flows)
    {
        var open = new Stack<string>([""]);                    // beginnings that still have to be continued
        while (open.TryPop(out string? order))
        {
            TState state = create();                           // everything from the beginning, with the steps in this order
            IEnumerator<bool>?[] running = [.. flows.Select(flow => flow(state).GetEnumerator())];
            foreach (char step in order)
            {
                Advance(step - 'A');
            }
            while (running.Any(flow => flow is not null))
            {
                int[] ready = [.. Enumerable.Range(0, running.Length).Where(i => running[i] is not null)];
                foreach (int other in ready.Skip(1).Reverse())
                {
                    open.Push(order + (char)('A' + other));    // to be explored later
                }
                order += (char)('A' + ready[0]);
                Advance(ready[0]);
            }
            yield return (order, state);

            void Advance(int i)
            {
                if (!running[i]!.MoveNext())
                {
                    running[i] = null;                         // this was the last step of the flow
                }
            }
        }
    }
}
