// Listing 31.2: LINQ is a library of generic extension methods on IEnumerable<T>
using System.Reflection;

int[] numbers = [5, 12, 8, 21, 3, 16];

// The same query written three ways: chained, as nested static calls, step by step
IEnumerable<int> chained = numbers.Where(n => n > 4).Select(n => n * 10);
IEnumerable<int> nested = Enumerable.Select(Enumerable.Where(numbers, n => n > 4), n => n * 10);
IEnumerable<int> filtered = numbers.Where(n => n > 4);
IEnumerable<int> stepByStep = filtered.Select(n => n * 10);
Console.WriteLine($"chained:      {string.Join(" ", chained)}");
Console.WriteLine($"nested:       {string.Join(" ", nested)}");
Console.WriteLine($"step by step: {string.Join(" ", stepByStep)}");

// What Where really is: two generic methods of the static class System.Linq.Enumerable
foreach (MethodInfo method in typeof(Enumerable).GetMethods())
{
    if (method.Name == "Where")
    {
        Console.WriteLine($"{method.Name}<{method.GetGenericArguments()[0].Name}>, extension: {method.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute))}");
        foreach (ParameterInfo parameter in method.GetParameters())
        {
            Console.WriteLine($"  {parameter.Name}: {parameter.ParameterType}");
        }
    }
}

// What a query returns: an object of an internal class, not a list of results
Console.WriteLine($"numbers.Where(...) is a {filtered.GetType().Name}");
Console.WriteLine($"...Select(...) is a {stepByStep.GetType().Name}");
Console.WriteLine($"it is a List<int>: {filtered is List<int>}, an IEnumerable<int>: {filtered is IEnumerable<int>}");
