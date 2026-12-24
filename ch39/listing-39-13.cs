// Listing 39.13: what the compiler says about locks (build only)
#pragma warning disable CS8321                                         // local functions that nobody calls
var gate = new Lock();
int number = 5;

async Task Pause() { lock (gate) { await Task.Delay(1); } }            // await in the body
void Value() { lock (number) { } }                                     // a value type
void Converted() { object o = gate; lock (o) { } }                     // no longer seen as a Lock
void Replaced() { lock (gate) { gate = new Lock(); } }                 // another object from now on

class Counter
{
    public int Count { get; private set; }
    public void Add() => Interlocked.Increment(ref Count);             // a property is not a variable
}
