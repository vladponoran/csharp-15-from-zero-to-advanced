// Listing 29.12: default values, params, and modifiers in lambda parameters
var greet = (string name, string greeting = "Hello") => $"{greeting}, {name}!";
Console.WriteLine(greet("Ana"));                     // the default value is used
Console.WriteLine(greet("Ion", "Welcome"));
Console.WriteLine($"type: {greet.GetType()}");       // not a Func: Func cannot hold a default value

var total = (params int[] amounts) =>                // params, as in a method
{
    int sum = 0;
    foreach (int amount in amounts)
    {
        sum += amount;
    }
    return sum;
};
Console.WriteLine($"total(): {total()}, total(5, 10, 20): {total(5, 10, 20)}, type: {total.GetType()}");

var greetLater = Greet;                              // a method group with a default value
Console.WriteLine($"{greetLater()} / type: {greetLater.GetType()}");

var increment = (ref int value) => value++;          // ref: also an anonymous delegate type
int counter = 5;
increment(ref counter);
Console.WriteLine($"counter: {counter}, type: {increment.GetType()}");

// C# 14: modifiers without types, the types come from the delegate.
TryParser parse = (text, out number) => int.TryParse(text, out number);
Console.WriteLine($"parse(\"12\"): {parse("12", out int n)} {n}");

static string Greet(string name = "reader") => $"Hi, {name}";

delegate bool TryParser(string text, out int number);
