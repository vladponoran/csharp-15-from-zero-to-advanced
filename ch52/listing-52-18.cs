// Listing 52.18: a program without a single pointer in its own code
#:property AllowUnsafeBlocks=true
Clock.Start(x => { });

static class Clock                                  // imagine that this class comes from a library
{
    public static void Start(Tick action) => Console.WriteLine("Start(Tick)");
    public static void Start(RawTick action) => Console.WriteLine("Start(RawTick)");
}
delegate void Tick(int count);
unsafe delegate void RawTick(int* count);
