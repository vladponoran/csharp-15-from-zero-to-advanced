// Exercise 40.4: an explorer that knows locks, and finds every deadlock
Show("both take A, then B", Explorer.Run(() => new Locks(), l => Transfer(l, "A", "B"), l => Transfer(l, "A", "B")));
Show("one takes B, then A", Explorer.Run(() => new Locks(), l => Transfer(l, "A", "B"), l => Transfer(l, "B", "A")));
Show("three in a circle", Explorer.Run(() => new Locks(), l => Transfer(l, "A", "B"), l => Transfer(l, "B", "C"), l => Transfer(l, "C", "A")));
Show("three, in alphabetical order", Explorer.Run(() => new Locks(), l => Transfer(l, "A", "B"), l => Transfer(l, "B", "C"), l => Transfer(l, "A", "C")));

static void Show(string title, IEnumerable<(string Order, bool Deadlock)> runs)
{
    var all = runs.ToList();
    string? example = all.Where(run => run.Deadlock).Select(run => run.Order).FirstOrDefault();
    Console.WriteLine($"{title}: {all.Count} orders, {all.Count(run => run.Deadlock)} deadlocks{(example is null ? "" : $", for example after {example}")}");
}

// Before each step, the flow says what must be true for the step to be possible
static IEnumerable<Func<bool>> Transfer(Locks locks, string first, string second)
{
    yield return () => locks.IsFree(first);
    locks.Take(first);
    yield return () => locks.IsFree(second);
    locks.Take(second);
    yield return () => true;
    locks.Release(second);
    locks.Release(first);
}

class Locks
{
    private readonly HashSet<string> taken = [];

    public bool IsFree(string name) => !taken.Contains(name);
    public void Take(string name) => taken.Add(name);
    public void Release(string name) => taken.Remove(name);
}

static class Explorer
{
    public static IEnumerable<(string Order, bool Deadlock)> Run<TState>(Func<TState> create, params Func<TState, IEnumerable<Func<bool>>>[] flows)
    {
        var open = new Stack<string>([""]);
        while (open.TryPop(out string? order))
        {
            TState state = create();
            IEnumerator<Func<bool>>?[] running = [.. flows.Select(flow => flow(state).GetEnumerator())];
            for (int i = 0; i < running.Length; i++)
            {
                Advance(i);                                    // up to the first condition; nothing has happened yet
            }
            foreach (char step in order)
            {
                Advance(step - 'A');
            }
            while (Ready() is [int first, .. int[] others])
            {
                foreach (int other in others)
                {
                    open.Push(order + (char)('A' + other));
                }
                order += (char)('A' + first);
                Advance(first);
            }
            yield return (order, Deadlock: running.Any(flow => flow is not null));   // somebody is left, and nobody can go on

            int[] Ready() => [.. Enumerable.Range(0, running.Length).Where(i => running[i]?.Current() == true)];

            void Advance(int i)
            {
                if (!running[i]!.MoveNext())
                {
                    running[i] = null;
                }
            }
        }
    }
}
