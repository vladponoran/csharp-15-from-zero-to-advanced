// Listing 11.4: lifted operators and three-valued logic with bool?
int? a = 10;
int? none = null;
int plain = 3;

Console.WriteLine($"a + plain = {a + plain}, a * none = [{a * none}], -none = [{-none}]");
int? counter = null;
counter++;                                          // still null: ++ is lifted too
Console.WriteLine($"counter after ++: [{counter}], counter is null: {counter is null}");

Console.WriteLine($"a > none: {a > none}, a < none: {a < none}, a == none: {a == none}, a != none: {a != none}");
int? other = null;
Console.WriteLine($"none == other: {none == other}, none >= other: {none >= other}, none <= other: {none <= other}");

// The same type of reasoning that SQL uses for NULL
bool?[] values = [true, false, null];
Console.WriteLine("x      y      | x & y  x | y  x ^ y");
foreach (bool? x in values)
{
    foreach (bool? y in values)
    {
        Console.WriteLine($"{Show(x),-6} {Show(y),-6} | {Show(x & y),-6} {Show(x | y),-6} {Show(x ^ y)}");
    }
}
bool? unknown = null;
Console.WriteLine($"!unknown = {Show(!unknown)}");

if (unknown == true)                                // the usual way to test a bool?
{
    Console.WriteLine("unknown == true");
}
else
{
    Console.WriteLine("unknown == true is false, so the else branch runs");
}
Console.WriteLine($"unknown ?? false = {unknown ?? false}, unknown.GetValueOrDefault() = {unknown.GetValueOrDefault()}");

static string Show(bool? value) => value switch
{
    true => "true",
    false => "false",
    null => "null",
};
