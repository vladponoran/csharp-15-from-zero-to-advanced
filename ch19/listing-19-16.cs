// Listing 19.16: a struct used through an interface
Counter counter = new Counter();
counter.Increment();

ICounter viaInterface = counter;              // boxing: the interface refers to a copy
viaInterface.Increment();
viaInterface.Increment();
Console.WriteLine($"counter: {counter.Value}, viaInterface: {viaInterface.Value}");

ICounter alias = viaInterface;                // no new box: the same object
alias.Increment();
Console.WriteLine($"viaInterface after alias.Increment(): {viaInterface.Value}");

object boxed = counter;
((ICounter)boxed).Increment();                // changes the box itself
((Counter)boxed).Increment();                 // unboxes and changes a copy
Console.WriteLine($"boxed: {((Counter)boxed).Value}");

BumpThroughInterface(counter);                // boxes a copy
Console.WriteLine($"after BumpThroughInterface: {counter.Value}");
BumpGeneric(counter);                         // no box, but still a copy
Console.WriteLine($"after BumpGeneric:          {counter.Value}");
BumpGenericRef(ref counter);                  // no box, no copy
Console.WriteLine($"after BumpGenericRef:       {counter.Value}");

ICounter[] counters = [new Counter(), new Counter()];   // two boxes
counters[0].Increment();
Console.WriteLine($"counters: {counters[0].Value}, {counters[1].Value}");

static void BumpThroughInterface(ICounter c) => c.Increment();

static void BumpGeneric<T>(T c) where T : ICounter => c.Increment();

static void BumpGenericRef<T>(ref T c) where T : ICounter => c.Increment();

interface ICounter
{
    int Value { get; }
    void Increment();
}

struct Counter : ICounter
{
    public int Value { get; private set; }

    public void Increment() => Value++;
}
