#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.19: generic types and methods whose arguments are known only at run time
using System.Collections;
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
object[] mixed = [3, "Dune", 5, new DateOnly(2027, 3, 26), "Emma", 8];

// A list with the right type for each kind of value
var lists = new Dictionary<Type, IList>();
foreach (object value in mixed)
{
    Type type = value.GetType();
    if (!lists.TryGetValue(type, out IList? list))
    {
        lists[type] = list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(type))!;
    }
    list.Add(value);
}
foreach (IList list in lists.Values)
{
    Console.WriteLine($"{list.GetType()}: {list.Count}");
}
Console.WriteLine($"a real list of numbers: {((List<int>)lists[typeof(int)]).Sum()}");

// The same with a method: from Largest<T>, first Largest<int> has to be made
MethodInfo definition = typeof(Tools).GetMethod(nameof(Tools.Largest))!;
Console.WriteLine($"the definition: {definition}, open: {definition.ContainsGenericParameters}");
foreach ((Type type, IList list) in lists)
{
    MethodInfo method = definition.MakeGenericMethod(type);
    Console.WriteLine($"{method}: {method.Invoke(null, [list])}");
}

Try(() => definition.Invoke(null, [new List<int>()]));
Try(() => definition.MakeGenericMethod(typeof(object)));
Try(() => typeof(Dictionary<,>).MakeGenericType(typeof(string)));

static void Try(Action action)
{
    try
    {
        action();
    }
    catch (Exception e)
    {
        Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    }
}

static class Tools
{
    public static T Largest<T>(List<T> items) where T : IComparable<T>
    {
        T largest = items[0];
        foreach (T item in items)
        {
            largest = item.CompareTo(largest) > 0 ? item : largest;
        }
        return largest;
    }
}
