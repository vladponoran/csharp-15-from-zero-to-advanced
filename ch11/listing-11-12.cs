// Listing 11.12: the null-conditional operators ?. and ?[], and ?? in chains
string? word = "  Hello  ";
string? none = null;

int? length = none?.Length;                         // int becomes int? after ?.
Console.WriteLine($"word?.Length = {word?.Length}, none?.Length is null: {length is null}");
Console.WriteLine($"word?.Trim().ToUpper() = {word?.Trim().ToUpper()}, none?.Trim().ToUpper() = [{none?.Trim().ToUpper()}]");

string?[]? words = ["alpha", null, "gamma"];
string?[]? noWords = null;
Console.WriteLine($"words?[0] = {words?[0]}, words?[1]?.Length = [{words?[1]?.Length}], noWords?[0] = [{noWords?[0]}]");

// Arguments are not evaluated when the receiver is null
string? result = none?.Replace("x", Expensive());
Console.WriteLine($"none?.Replace(..., Expensive()) = [{result}] (Expensive was not called)");
result = word?.Replace("l", Expensive());
Console.WriteLine($"word?.Replace(\"l\", Expensive()) = [{result}]");

// ?? supplies the value for null, and chains from left to right
string? first = null, second = null, third = "third";
Console.WriteLine($"first ?? second ?? third ?? \"none\" = {first ?? second ?? third ?? "none"}");
Console.WriteLine($"none?.Length ?? -1 = {none?.Length ?? -1}, (none?.Length > 3) = {none?.Length > 3}");
int? count = 5;
Console.WriteLine($"count ?? 0 + 1 = {count ?? 0 + 1}, (count ?? 0) + 1 = {(count ?? 0) + 1}");
var widened = count ?? 7L;                          // int? ?? long: the result is a long
Console.WriteLine($"count ?? 7L = {widened}, of type {widened.GetType().Name}");

// ?? with throw, and ??= that evaluates its right side only when needed
try
{
    string name = none ?? throw new ArgumentException("A name is required.");
    Console.WriteLine(name);
}
catch (ArgumentException e)
{
    Console.WriteLine($"?? throw: {e.Message}");
}
int[]? cache = null;
cache ??= Create();
cache ??= Create();                                 // already set: Create is not called again
Console.WriteLine($"cache.Length = {cache.Length}");

static string Expensive()
{
    Console.WriteLine("  (Expensive called)");
    return "L";
}

static int[] Create()
{
    Console.WriteLine("  (Create called)");
    return new int[4];
}
