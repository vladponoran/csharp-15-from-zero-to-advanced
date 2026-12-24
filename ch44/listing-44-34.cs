// Listing 44.34: one object or many
#:property PublishAot=false
#:property Optimize=true
using System.Diagnostics;
using System.Text.RegularExpressions;

const string Pattern = @"^(?<verb>lend|return) (?<isbn>97[89]-\d{10})(?: to (?<id>\d+))?\z";
const string Line = "lend 978-0441013593 to 2";
var one = new Regex(Pattern);
Console.WriteLine($"the static methods remember {Regex.CacheSize} patterns");

Measure("one object", _ => one.IsMatch(Line));
Measure("static method", _ => Regex.IsMatch(Line, Pattern));
Measure("static, 30 patterns", i => Regex.IsMatch(Line, $"{Pattern}|{i % 30}"));
Measure("new object each time", _ => new Regex(Pattern).IsMatch(Line));
Measure("new Compiled each time", _ => new Regex(Pattern, RegexOptions.Compiled).IsMatch(Line));

// Several threads may use the same object
int found = 0;
Parallel.For(0, 10_000, i => Interlocked.Add(ref found, one.IsMatch(Line) ? 1 : 0));
Console.WriteLine($"in parallel: {found}");

static void Measure(string name, Func<int, bool> work)
{
    for (int i = 0; i < 100; i++)
    {
        work(i);
    }
    long start = Stopwatch.GetTimestamp();
    int rounds = 0;
    while (Stopwatch.GetElapsedTime(start).TotalMilliseconds < 300)
    {
        work(rounds++);
    }
    Console.WriteLine($"{name,-23} {Stopwatch.GetElapsedTime(start).TotalMicroseconds / rounds,8:0.0} microseconds");
}
