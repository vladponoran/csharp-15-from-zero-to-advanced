// Listing 29.11: the natural type of lambdas and method groups, and overloads chosen by a lambda
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var twice = (int x) => x * 2;                      // natural type: Func<int, int>
var hello = () => Console.WriteLine("hello");      // natural type: Action
var mixed = (bool b) => { if (b) return 1; return 2.5; };   // int and double: Func<bool, double>
var choose = object (bool b) => b ? 1 : "one";     // an explicit return type
var sqrt = Math.Sqrt;                              // a method group with one overload
var readLine = Console.ReadLine;

Show("twice", twice);
Show("hello", hello);
Show("mixed", mixed);
Show("choose", choose);
Show("sqrt", sqrt);
Show("readLine", readLine);

Delegate anyDelegate = (string s) => s.Length;     // a lambda converted to Delegate gets its natural type
object anyObject = () => 42;
Show("anyDelegate", anyDelegate);
Console.WriteLine($"anyDelegate.DynamicInvoke(\"Emma\") = {anyDelegate.DynamicInvoke("Emma")}, anyObject is Func<int>: {anyObject is Func<int>}");

twice = x => x + 100;                              // the variable keeps its type Func<int, int>
Console.WriteLine($"twice(1) now: {twice(1)}, mixed(false): {mixed(false)}, choose(false): {choose(false)}");

// Overload resolution looks at the lambda's body.
Runner.Run(() => int.Parse("42"));                 // returns a value: Func<int> fits, Action does too
Runner.Run(() => Console.Write(""));               // returns nothing: only Action fits
Runner.Pick(() => 1);                              // 1 is an int: Func<int> is better than Func<double>
Runner.Pick(() => 1.5);                            // only Func<double> fits

static void Show(string name, Delegate d) => Console.WriteLine($"{name,-12}{d.GetType()}");

static class Runner
{
    public static void Run(Func<int> f) => Console.WriteLine($"Run(Func<int>) got {f()}");
    public static void Run(Action a) => Console.WriteLine("Run(Action)");
    public static void Pick(Func<int> f) => Console.WriteLine($"Pick(Func<int>) got {f()}");
    public static void Pick(Func<double> f) => Console.WriteLine($"Pick(Func<double>) got {f()}");
}
