// Listing 24.28: generic types are real types at run time
Type ints = typeof(Shelf<int>);
Type strings = typeof(Shelf<string>);
Type open = typeof(Shelf<>);

Console.WriteLine($"Shelf<int>:    {ints.Name}, generic: {ints.IsGenericType}, definition: {ints.IsGenericTypeDefinition}");
Console.WriteLine($"Shelf<>:       {open.Name}, generic: {open.IsGenericType}, definition: {open.IsGenericTypeDefinition}");
Console.WriteLine($"same type:     {ints == strings}, same definition: {ints.GetGenericTypeDefinition() == strings.GetGenericTypeDefinition()}");
Console.WriteLine($"argument:      {ints.GetGenericArguments()[0].Name}, {strings.GetGenericArguments()[0].Name}");
Console.WriteLine($"two arguments: {typeof(Pair<string, int>).Name}, open parameters: {string.Join<Type>(", ", typeof(Pair<,>).GetGenericArguments())}");

object shelf = new Shelf<int>();
Console.WriteLine($"is Shelf<int>: {shelf is Shelf<int>}, is Shelf<long>: {shelf is Shelf<long>}, is Shelf<object>: {shelf is Shelf<object>}");

Type built = open.MakeGenericType(typeof(DateOnly));
Console.WriteLine($"built:         {built.Name}<{built.GetGenericArguments()[0].Name}>, same as typeof: {built == typeof(Shelf<DateOnly>)}");

Inspect.Show(42);
Inspect.Show("Dune");
Inspect.Show<object>("Dune");

class Shelf<T> { }
class Pair<T1, T2> { }

static class Inspect
{
    public static void Show<T>(T value) =>
        Console.WriteLine($"T is {typeof(T).Name}, the value is a {value!.GetType().Name}");
}
