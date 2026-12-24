// Listing 30.3: what the compiler generates for a field-like event
using System.Reflection;

const BindingFlags All = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
foreach (MemberInfo member in typeof(Kettle).GetMembers(All))
{
    string details = member switch
    {
        FieldInfo f => $"field of type {f.FieldType.Name}, private: {f.IsPrivate}",
        MethodInfo m => $"method, public: {m.IsPublic}, special name: {m.IsSpecialName}",
        EventInfo e => $"event of type {e.EventHandlerType!.Name}",
        _ => member.MemberType.ToString(),
    };
    Console.WriteLine($"{member.Name,-19}{details}");
}

var kettle = new Kettle();
kettle.Boiled += t => Console.WriteLine($"first listener: {t}");
kettle.Boiled += t => Console.WriteLine($"second listener: {t}");
kettle.Heat();
Console.WriteLine($"listeners inside the field: {kettle.ListenerCount}");

sealed class Kettle
{
    public event Action<int>? Boiled;

    public int ListenerCount => Boiled?.GetInvocationList().Length ?? 0;   // inside: the field

    public void Heat() => Boiled?.Invoke(100);
}
