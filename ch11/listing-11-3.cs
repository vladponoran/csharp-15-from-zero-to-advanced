// Listing 11.3: nullable value types: int?, HasValue, Value and the alternatives
int? score = 87;
int? missing = null;
Nullable<int> sameType = 5;                         // int? is a shorter name for Nullable<int>

Console.WriteLine($"score: HasValue {score.HasValue}, Value {score.Value}; missing: HasValue {missing.HasValue}");
Console.WriteLine($"typeof(int?) == typeof(Nullable<int>): {typeof(int?) == typeof(Nullable<int>)}, sameType = {sameType}");
int?[] slots = new int?[2];                         // an array of nullable ints
Console.WriteLine($"default(int?) is null: {default(int?) is null}, slots[0] is null: {slots[0] is null}");

Console.WriteLine($"GetValueOrDefault(): {missing.GetValueOrDefault()}, GetValueOrDefault(-1): {missing.GetValueOrDefault(-1)}, missing ?? -1: {missing ?? -1}");
int forced = (int)score;                            // explicit: throws if there is no value
int total = score ?? 0;                             // int? to int needs a decision about null
Console.WriteLine($"total = {total}, forced = {forced}");

if (score is int value)                             // the type pattern unwraps the value
{
    Console.WriteLine($"score is int value: {value}");
}
if (missing is not int)
{
    Console.WriteLine("missing is not int: it has no value");
}

// Members that work without a value, and those that do not
Console.WriteLine($"missing.ToString() = \"{missing.ToString()}\", missing.Equals(null) = {missing.Equals(null)}, missing.GetHashCode() = {missing.GetHashCode()}");
try
{
    Console.WriteLine(missing!.Value);              // ! silences the warning only (section 11.5)
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"missing.Value: {e.GetType().Name}: {e.Message}");
}
try
{
    int bad = (int)missing!;
    Console.WriteLine(bad);
}
catch (InvalidOperationException)
{
    Console.WriteLine("(int)missing: InvalidOperationException");
}

// Boxing: a nullable without a value becomes null, one with a value becomes its value
int? another = 87;
object? boxedScore = another;
object? boxedMissing = missing;
Console.WriteLine($"boxedScore is {boxedScore.GetType().Name}, boxedMissing is null: {boxedMissing is null}");

int? parsed = ParseOrNull("42");
int? notParsed = ParseOrNull("forty-two");
Console.WriteLine($"ParseOrNull: {parsed}, [{notParsed}]");

static int? ParseOrNull(string text) => int.TryParse(text, out int number) ? number : null;
