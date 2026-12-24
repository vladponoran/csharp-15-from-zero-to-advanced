// Listing 47.25: to what an attribute belongs
using System.Reflection;

[assembly: Note("the whole program")]
[module: Note("the file")]

const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

Show("assembly", typeof(Book).Assembly.GetCustomAttribute<NoteAttribute>());
Show("module", typeof(Book).Module.GetCustomAttribute<NoteAttribute>());
Show("class", typeof(Book).GetCustomAttribute<NoteAttribute>());
foreach (ConstructorInfo constructor in typeof(Book).GetConstructors())
{
    Show("constructor", constructor.GetCustomAttribute<NoteAttribute>());
    foreach (ParameterInfo parameter in constructor.GetParameters())
    {
        Show($"  parameter {parameter.Name}", parameter.GetCustomAttribute<NoteAttribute>());
    }
}
foreach (MemberInfo member in (MemberInfo[])[.. typeof(Book).GetProperties(), .. typeof(Book).GetFields(All)])
{
    Show($"{member.MemberType} {member.Name}", member.GetCustomAttribute<NoteAttribute>());
}
MethodInfo find = typeof(Book).GetMethod("Find")!;
Show("method", find.GetCustomAttribute<NoteAttribute>());
Show("  its result", find.ReturnParameter.GetCustomAttribute<NoteAttribute>());
Show("  its type parameter", find.GetGenericArguments()[0].GetCustomAttribute<NoteAttribute>());

static void Show(string where, NoteAttribute? note) => Console.WriteLine($"{where,-36} {note?.Text ?? "-"}");

[AttributeUsage(AttributeTargets.All)]
class NoteAttribute(string text) : Attribute { public string Text => text; }

[method: Note("the primary constructor")]
[Note("the class")]
record Book([Note("only the parameter")] string Title, [property: Note("the property")] int Year, [field: Note("the field")] int Pages)
{
    [field: Note("the hidden field")]
    public int Copies { get; set; }

    [Note("the method")]
    [return: Note("what comes back")]
    public T Find<[Note("the type")] T>(T start) => start;
}
