// Listing 29.7: the standard delegate types Func, Action, Predicate, Comparison, Converter
Func<int> roll = RollFour;                       // no parameters, returns int
Func<int, int, int> add = Add;                   // two int parameters, the LAST type is the result
Action greet = SayHello;                         // no parameters, no result
Action<string, int> repeat = Repeat;             // two parameters, no result
Console.WriteLine($"roll: {roll()}, add: {add(2, 3)}");
greet();
repeat("ab", 3);

Predicate<int> isEven = IsEven;                  // T -> bool, "does it qualify?"
Comparison<string> byLength = ByLength;          // (T, T) -> int, "which comes first?"
Converter<int, string> toRoman = ToRoman;        // TInput -> TOutput
string[] titles = ["Walden", "Emma", "Middlemarch"];
Array.Sort(titles, byLength);                    // Array.Sort accepts a Comparison<T>
Console.WriteLine($"isEven(4): {isEven(4)}, sorted: {string.Join(", ", titles)}, toRoman(4): {toRoman(4)}");

// Same signature, different types: Predicate<int> is not a Func<int, bool>.
Func<int, bool> asFunc = new Func<int, bool>(isEven);   // a new delegate that calls isEven
Func<int, bool> viaInvoke = isEven.Invoke;               // the same, through the Invoke method
Console.WriteLine($"asFunc(7): {asFunc(7)}, viaInvoke(8): {viaInvoke(8)}");

Console.WriteLine(typeof(Func<int, int, int>));
Console.WriteLine(typeof(Action<string, int>));
Console.WriteLine(typeof(Func<,,,,,,,,,,,,,,,,>).GetGenericArguments().Length);   // the largest Func

static int RollFour() => 4;
static int Add(int a, int b) => a + b;
static void SayHello() => Console.WriteLine("hello");
static void Repeat(string text, int times)
{
    for (int i = 0; i < times; i++)
    {
        Console.Write(text);
    }
    Console.WriteLine();
}
static bool IsEven(int n) => n % 2 == 0;
static int ByLength(string a, string b) => a.Length.CompareTo(b.Length);
static string ToRoman(int n) => n switch { 1 => "I", 2 => "II", 3 => "III", 4 => "IV", _ => "?" };
