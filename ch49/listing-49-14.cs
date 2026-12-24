// Listing 49.14: test classes run at the same time, unless they belong to the same collection
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class First { [Fact] public Task Test() => Desk.WorkAsync("First"); }

public class Second { [Fact] public Task Test() => Desk.WorkAsync("Second"); }

[Collection("one after the other")]
public class Third { [Fact] public Task Test() => Desk.WorkAsync("Third"); }

[Collection("one after the other")]
public class Fourth { [Fact] public Task Test() => Desk.WorkAsync("Fourth"); }

static class Desk
{
    private static readonly Lock gate = new();
    private static readonly List<string> inside = [];

    public static async Task WorkAsync(string name)
    {
        lock (gate) { inside.Add(name); }
        await Task.Delay(300, TestContext.Current.CancellationToken);
        lock (gate)
        {
            Console.WriteLine($"{name,-6} was running together with: {string.Join(", ", inside.Where(n => n != name).Order())}");
        }
        await Task.Delay(300, TestContext.Current.CancellationToken);
        lock (gate) { inside.Remove(name); }
    }
}
