// Listing 29.22: three traps of capturing: lazy stages, a variable changed later, a shared closure
using Stages;

// 1. A captured variable is read when the lambda runs, and a lazy stage runs during the walk.
int[] years = [1813, 1815, 1965, 1974];
int limit = 1900;
IEnumerable<int> modern = years.Filter(y => y > limit);
limit = 1970;                                             // changed after the stage was built
Console.WriteLine($"modern: {string.Join(", ", modern)}");   // the walk sees 1970

// 2. Building several filters in a loop over a shared variable.
List<IEnumerable<int>> byCentury = [];
for (int century = 19; century <= 20; century++)
{
    byCentury.Add(years.Filter(y => y / 100 + 1 == century));   // all share one century
}
Console.WriteLine($"19th: [{string.Join(", ", byCentury[0])}], 20th: [{string.Join(", ", byCentury[1])}]");

// 3. Two lambdas of the same scope share ONE closure object: the small one keeps the big array alive.
var (small, big) = MakeTwo();
Console.WriteLine($"same Target: {ReferenceEquals(small.Target, big.Target)}, small(): {small()}");

static (Func<int> Small, Func<int> Big) MakeTwo()
{
    int id = 7;
    byte[] buffer = new byte[10_000_000];                 // 10 MB
    Func<int> small = () => id;                           // needs only id...
    Func<int> big = () => buffer.Length;                  // ...but id and buffer share a closure
    return (small, big);
}

namespace Stages
{
    public static class SequenceStages
    {
        extension<T>(IEnumerable<T> source)
        {
            public IEnumerable<T> Filter(Func<T, bool> keep)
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
    }
}
