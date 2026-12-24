// Listing 13.18: objects that refer to each other in a cycle are still collected
using System.Runtime.CompilerServices;

WeakReference[] unreachable = CreateCycle("Ana", "Bogdan");
Person kept = new Person("Carmen");
kept.SetFriend(new Person("Dan"));
kept.GetFriend()!.SetFriend(kept);                  // a second cycle, still reachable from kept
WeakReference keptWatch = new WeakReference(kept.GetFriend());

Report("before collection", unreachable, keptWatch);
GC.Collect();                                       // force a full collection, only for the demonstration
Report("after collection", unreachable, keptWatch);
GC.KeepAlive(kept);                                 // kept is used up to this line

[MethodImpl(MethodImplOptions.NoInlining)]          // its locals must disappear when it returns
static WeakReference[] CreateCycle(string first, string second)
{
    Person a = new Person(first);
    Person b = new Person(second);
    a.SetFriend(b);
    b.SetFriend(a);                                 // a -> b -> a: a cycle
    return [new WeakReference(a), new WeakReference(b)];
}

static void Report(string label, WeakReference[] cycle, WeakReference other)
{
    Console.WriteLine($"{label}: Ana alive = {cycle[0].IsAlive}, Bogdan alive = {cycle[1].IsAlive}, " +
        $"Dan alive = {other.IsAlive}");
}

class Person
{
    private readonly string name;
    private Person? friend;

    public Person(string name)
    {
        this.name = name;
    }

    public Person? GetFriend() => friend;

    public void SetFriend(Person friend)
    {
        this.friend = friend;
    }
}
