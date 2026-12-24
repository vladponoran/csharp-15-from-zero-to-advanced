// Listing 29.2: a delegate is an object, with a type, a target and a method
Transform byStatic = Double;
var counter = new Counter(10);
Transform byInstance = counter.AddTo;         // remembers the method AND the object

Type type = typeof(Transform);
Console.WriteLine($"{type.Name}: class {type.IsClass}, sealed {type.IsSealed}");
for (Type? t = type.BaseType; t is not null; t = t.BaseType)
{
    Console.WriteLine($"  derives from {t.FullName}");
}

Console.WriteLine($"static:   Target is null: {byStatic.Target is null}, Method: {byStatic.Method.Name}");
Console.WriteLine($"instance: Target: {byInstance.Target}, Method: {byInstance.Method.Name}");
Console.WriteLine($"byInstance(5) = {byInstance(5)}, and again: {byInstance(5)}");

Transform same = counter.AddTo;
Transform other = new Counter(10).AddTo;
Console.WriteLine($"same object and method: == {byInstance == same}, ReferenceEquals {ReferenceEquals(byInstance, same)}");
Console.WriteLine($"another object:         == {byInstance == other}");

Transform? missing = null;
Console.WriteLine($"missing?.Invoke(5) is null: {missing?.Invoke(5) is null}");
try
{
    missing!(5);
}
catch (NullReferenceException)
{
    Console.WriteLine("calling a null delegate throws NullReferenceException");
}

static int Double(int value) => value * 2;

delegate int Transform(int value);

sealed class Counter(int start)
{
    private int calls;
    public int AddTo(int value) => value + start + ++calls;    // uses the state of its object
    public override string ToString() => $"Counter(start {start}, calls {calls})";
}
