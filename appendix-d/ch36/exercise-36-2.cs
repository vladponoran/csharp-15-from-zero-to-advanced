// Exercise 36.2: what the lambdas of a loop capture
const int Count = 5;

// (a) The original: every task reads the one variable i, after the loop has ended
var tasks = new Task<int>[Count];
for (int i = 0; i < Count; i++)
{
    tasks[i] = Task.Run(() => { Thread.Sleep(50); return i * i; });
}
Print("shared i");

// (b1) A copy in the body of the loop
for (int i = 0; i < Count; i++)
{
    int n = i;
    tasks[i] = Task.Run(() => { Thread.Sleep(50); return n * n; });
}
Print("a copy");

// (b2) foreach has a new variable in every iteration, and so has the parameter of Select
foreach (int n in Enumerable.Range(0, Count))
{
    tasks[n] = Task.Run(() => { Thread.Sleep(50); return n * n; });
}
Print("foreach");
tasks = Enumerable.Range(0, Count).Select(n => Task.Run(() => { Thread.Sleep(50); return n * n; })).ToArray();
Print("Select");

// (b3) No capture at all: the value travels as the state argument
for (int i = 0; i < Count; i++)
{
    tasks[i] = Task.Factory.StartNew(static state => { Thread.Sleep(50); return (int)state! * (int)state; }, i);
}
Print("state argument");

void Print(string label) => Console.WriteLine($"{label,-15} {string.Join(" ", tasks.Select(t => t.Result))}");
