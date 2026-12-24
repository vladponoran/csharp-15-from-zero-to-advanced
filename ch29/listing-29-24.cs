// Listing 29.24: what creating a delegate costs, measured in bytes allocated per call
using System.Runtime.CompilerServices;

int[] values = [1, 2, 3];
var scaler = new Scaler(3);

Measure("lambda, no capture", () => Work.NoCapture(values));
Measure("static lambda", () => Work.StaticLambda(values));
Measure("static method group", () => Work.StaticMethodGroup(values));
Measure("lambda capturing a local", () => Work.CapturesLocal(values, 3));
Measure("instance method group", () => Work.InstanceMethodGroup(values, scaler));
Measure("local function, called", () => Work.LocalFunctionCalled(values, 3));
Measure("local function as delegate", () => Work.LocalFunctionAsDelegate(values, 3));
Measure("capture, branch not taken", () => Work.CaptureNotTaken(values, 3, useIt: false));

static void Measure(string label, Func<int> action)
{
    const int Calls = 10_000;
    long perCall = 0;
    for (int round = 0; round < 3; round++)            // the last round counts: after warm-up
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < Calls; i++)
        {
            action();
        }
        perCall = (GC.GetAllocatedBytesForCurrentThread() - before) / Calls;
    }
    Console.WriteLine($"{label,-28}{perCall,4} bytes per call");
}

sealed class Scaler(int factor)
{
    public int Scale(int x) => x * factor;
}

static class Work
{
    [MethodImpl(MethodImplOptions.NoInlining)]         // the delegate really leaves the caller
    static int Sum(int[] values, Func<int, int> f)
    {
        int total = 0;
        foreach (int v in values)
        {
            total += f(v);
        }
        return total;
    }

    static int Triple(int x) => x * 3;

    public static int NoCapture(int[] values) => Sum(values, x => x * 3);
    public static int StaticLambda(int[] values) => Sum(values, static x => x * 3);
    public static int StaticMethodGroup(int[] values) => Sum(values, Triple);
    public static int CapturesLocal(int[] values, int factor) => Sum(values, x => x * factor);
    public static int InstanceMethodGroup(int[] values, Scaler scaler) => Sum(values, scaler.Scale);

    public static int LocalFunctionCalled(int[] values, int factor)
    {
        int total = 0;
        foreach (int v in values)
        {
            total += Scale(v);                         // a direct call: the closure is a struct
        }
        return total;

        int Scale(int x) => x * factor;
    }

    public static int LocalFunctionAsDelegate(int[] values, int factor)
    {
        return Sum(values, Scale);                     // converted to a delegate: a class closure

        int Scale(int x) => x * factor;
    }

    public static int CaptureNotTaken(int[] values, int factor, bool useIt)
    {
        if (useIt)
        {
            return Sum(values, x => x * factor);       // factor is captured by this lambda...
        }
        return values.Length;                          // ...so its closure exists even on this path
    }
}
