// Listing 19.17: nullable value types: boxing, and nullable versions of your own structs
int? some = 5;
int? none = null;

object? boxedSome = some;                     // boxes the int inside, not the Nullable<int>
object? boxedNone = none;                     // no box at all: a null reference
Console.WriteLine($"boxedSome: {boxedSome}, type {boxedSome?.GetType()}");
Console.WriteLine($"boxedNone is null: {boxedNone is null}");
Console.WriteLine($"some.GetType(): {some.GetType()}");

int? fromBox = (int?)boxedSome;               // a boxed int unboxes to int? as well
int? fromNull = (int?)boxedNone;              // null unboxes to an empty int?
Console.WriteLine($"fromBox: {fromBox}, fromNull.HasValue: {fromNull.HasValue}");

object plain = 8;
int? alsoFine = (int?)plain;                  // a box made from an int, unboxed as int?
Console.WriteLine($"alsoFine: {alsoFine}");

try
{
    int crash = (int)boxedNone!;              // unboxing null to int
}
catch (NullReferenceException e)
{
    Console.WriteLine($"(int)null: {e.GetType().Name}");
}

Console.WriteLine($"boxedSome is int: {boxedSome is int}, boxedSome is int?: {boxedSome is int?}");

Point? here = new Point(3, 4);
Point? nowhere = null;
Point copy = here.Value;                      // Value returns a copy
copy.X = 100;
Console.WriteLine($"copy.X: {copy.X}, here.Value.X: {here.Value.X}");
Console.WriteLine($"here?.X: {here?.X}, nowhere?.X is null: {nowhere?.X is null}");
Console.WriteLine($"GetValueOrDefault: {nowhere.GetValueOrDefault().X}, with a fallback: {nowhere.GetValueOrDefault(new Point(9, 9)).X}");
Console.WriteLine($"here == null: {here == null}, nowhere == null: {nowhere == null}");

struct Point(int x, int y)
{
    public int X = x;
    public int Y = y;
}
