// Exercise 27.4: methods that ask for the smallest interface
using System.Collections.Immutable;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double[] scores = [7.5, 9.0, 6.0, 8.5];
List<double> more = [5.0, 9.5];
ImmutableArray<double> fixedScores = [10.0];

Console.WriteLine($"median:   {Median(scores)}, {Median(more)}, {Median(fixedScores)}");
Console.WriteLine($"distinct: {CountDistinct(["sf", "sf", "poetry"])}, {CountDistinct(scores)}");

List<string> target = ["Dune"];
string[] fixedTarget = ["Dune", "Emma"];
Console.WriteLine($"AddAll to a list:  {AddAll(target, ["Emma", "Walden"])} -> {string.Join(", ", target)}");
Console.WriteLine($"AddAll to array:   {AddAll(fixedTarget, ["Walden"])} -> {string.Join(", ", fixedTarget)}");

static double Median(IReadOnlyList<double> values)
{
    ArgumentOutOfRangeException.ThrowIfZero(values.Count);
    double[] sorted = new double[values.Count];
    for (int i = 0; i < values.Count; i++)
    {
        sorted[i] = values[i];
    }
    Array.Sort(sorted);                                         // never sort the caller's collection
    int middle = sorted.Length / 2;
    return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
}

static int CountDistinct<T>(IEnumerable<T> items)
{
    var seen = new HashSet<T>();
    foreach (T item in items)
    {
        seen.Add(item);
    }
    return seen.Count;
}

static bool AddAll<T>(ICollection<T> target, IEnumerable<T> source)
{
    if (target.IsReadOnly)                                      // arrays and read-only wrappers
    {
        return false;
    }
    foreach (T item in source)
    {
        target.Add(item);
    }
    return true;
}
