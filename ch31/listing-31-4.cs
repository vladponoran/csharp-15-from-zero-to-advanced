// Listing 31.4: an operator with LINQ's name, imported from another namespace, is ambiguous (build only)
using Stages;

int[] numbers = [5, 12, 8, 21, 3, 16];
var big = numbers.Where(n => n > 10);              // CS0121: Stages.Where or System.Linq.Enumerable.Where?
var small = numbers.Matching(n => n < 10);         // a name of its own: no competition

namespace Stages
{
    static class Sequences
    {
        extension<T>(IEnumerable<T> source)
        {
            public IEnumerable<T> Where(Func<T, bool> predicate)
            {
                foreach (T item in source)
                {
                    if (predicate(item))
                    {
                        yield return item;
                    }
                }
            }

            public IEnumerable<T> Matching(Func<T, bool> predicate) => source.Where(predicate);
        }
    }
}
