// Listing 29.16: one general stage with a function instead of many specific stages
using Stages;

int[] numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
string[] titles = ["Dune", "Emma", "Walden", "Middlemarch", "Persuasion"];

// Section 28.4 needed Evens() and Squares(); now the caller says what to keep and how to map.
Console.WriteLine(string.Join(" ", numbers.Filter(n => n % 2 == 0).Map(n => n * n)));
Console.WriteLine(string.Join(" ", titles.Filter(t => t.Length > 5).Map(t => t.ToUpperInvariant())));
Console.WriteLine(string.Join(" ", titles.Map(t => t.Length).Filter(n => n % 2 == 0)));

// Still lazy: each element travels through both functions before the next one is read.
var pipeline = numbers
    .Filter(n => { Console.Write($"[test {n}] "); return n > 7; })
    .Map(n => { Console.Write($"[map {n}] "); return n * 10; });
Console.WriteLine("pipeline built");
foreach (int value in pipeline)
{
    Console.Write($"=> {value}  ");
}
Console.WriteLine();

try
{
    var broken = numbers.Filter(null!);              // checked at the call, not during the walk
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"Filter(null): {e.ParamName}");
}

namespace Stages
{
    public static class SequenceStages
    {
        extension<T>(IEnumerable<T> source)
        {
            public IEnumerable<T> Filter(Func<T, bool> keep)
            {
                ArgumentNullException.ThrowIfNull(keep);
                return Iterate(source, keep);

                // A lambda cannot contain yield; a local function can.
                static IEnumerable<T> Iterate(IEnumerable<T> source, Func<T, bool> keep)
                {
                    foreach (T item in source)
                    {
                        if (keep(item))
                        {
                            yield return item;
                        }
                    }
                }
            }

            public IEnumerable<TResult> Map<TResult>(Func<T, TResult> transform)
            {
                ArgumentNullException.ThrowIfNull(transform);
                return Iterate(source, transform);

                static IEnumerable<TResult> Iterate(IEnumerable<T> source, Func<T, TResult> transform)
                {
                    foreach (T item in source)
                    {
                        yield return transform(item);
                    }
                }
            }
        }
    }
}
