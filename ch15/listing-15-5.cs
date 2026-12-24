// Listing 15.5: what the compiler refuses with static members
Counter counter = new Counter();
Console.WriteLine(counter.Total);                   // CS0176: a static member through an object
Console.WriteLine(Counter.Step);                    // CS0120: an instance member through the class

class Counter
{
    public static int Total;
    public int Step = 1;

    public static void Add()
    {
        Total += Step;                              // CS0120: which object's Step?
        this.Step = 2;                              // CS0026: no this in a static method
    }

    public void Next()
    {
        Total += Step;                              // fine: an instance method sees both

        static void Twice() => Total += Step * 2;   // CS8422: a static local function has no this
        Twice();
    }
}

class Gauge(int start)
{
    public int Value { get; set; } = start;          // fine: an instance member

    public static int Limit => start * 10;          // CS9105: a static member has no constructor call
}
