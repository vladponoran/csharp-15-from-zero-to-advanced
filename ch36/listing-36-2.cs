// Listing 36.2: starting threads, and waiting for them with Join
Console.WriteLine($"main is thread {Environment.CurrentManagedThreadId}");

var kettle = new Thread(BoilWater) { Name = "kettle" };
var toaster = new Thread(MakeToast) { Name = "toaster" };
Console.WriteLine($"before Start: {kettle.ThreadState}, IsAlive: {kettle.IsAlive}");

kettle.Start();                                   // returns at once
toaster.Start();
Console.WriteLine("main: both started, laying the table");

kettle.Join();                                    // waits until the thread has finished
toaster.Join();
Console.WriteLine($"after Join: {kettle.ThreadState}, IsAlive: {kettle.IsAlive}");
Console.WriteLine("main: breakfast is ready");

try
{
    kettle.Start();                               // a thread runs once
}
catch (ThreadStateException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static void BoilWater()
{
    for (int degrees = 40; degrees <= 100; degrees += 30)
    {
        Thread.Sleep(100);                        // this thread waits; the others go on
        Say($"water at {degrees} degrees");
    }
}

static void MakeToast()
{
    for (int slice = 1; slice <= 3; slice++)
    {
        Thread.Sleep(80);
        Say($"slice {slice} is ready");
    }
}

static void Say(string text) =>
    Console.WriteLine($"  [{Thread.CurrentThread.Name}, thread {Environment.CurrentManagedThreadId}] {text}");
