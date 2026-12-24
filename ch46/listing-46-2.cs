// Listing 46.2: an object grows old
using System.Runtime.CompilerServices;

string[] shelf = new string[2];
shelf[0] = new string('a', 3);
WeakReference forgotten = Forget();
Report("at the beginning");

GC.Collect(0);                                                 // only for the demonstration
shelf[1] = new string('b', 3);
Report("after a collection of generation 0");

GC.Collect(0);
Report("after another one");

GC.Collect(1);
Report("after a collection of generations 0 and 1");

GC.Collect();
Report("after a full collection");

void Report(string when)
{
    string second = shelf[1] is null ? "-" : $"{GC.GetGeneration(shelf[1])}";
    Console.WriteLine($"{when,-42} first: {GC.GetGeneration(shelf[0])}, second: {second}, forgotten: {(forgotten.IsAlive ? "in memory" : "gone")}");
}

[MethodImpl(MethodImplOptions.NoInlining)]                     // its locals disappear when it returns
static WeakReference Forget() => new(new object());
