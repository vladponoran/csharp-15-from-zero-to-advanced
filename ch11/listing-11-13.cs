// Listing 11.13: null-conditional assignment (C# 14): a?[i] = x and a?.P = x
using System.Text;

int[]? scores = null;
scores?[0] = Next("first");                         // scores is null: nothing happens, Next is not called
Console.WriteLine($"scores is null: {scores is null}");

scores = [10, 20, 30];
scores?[0] = Next("second");                        // scores is not null: the assignment runs
scores?[1] += 5;                                    // compound assignment works too
Console.WriteLine($"scores: {string.Join(", ", scores!)}");          // ! explained in section 11.5

StringBuilder? log = null;
log?.Append("never written");                       // a method call, as before C# 14
log?.Length = 0;                                    // a property assignment, new in C# 14
Console.WriteLine($"log is null: {log is null}");

log = new StringBuilder("old text");
log?.Length = 0;                                    // clears the builder
log?.Append("new text");
Console.WriteLine($"log: [{log}]");

string?[] names = ["Ana", null];
names?[1] ??= "unknown";                            // ??= combined with ?[]
Console.WriteLine($"names: {string.Join(", ", names!)}");

static int Next(string label)
{
    Console.WriteLine($"  Next({label}) called");
    return 99;
}
