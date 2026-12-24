// Listing 47.24: attributes and inheritance, and the same attribute more than once
using System.Reflection;

foreach (Type type in (Type[])[typeof(Publication), typeof(Book)])
{
    Console.WriteLine($"{type.Name}: {Tags(type, inherit: true)}; directly on it: {Tags(type, inherit: false)}");
}
Console.WriteLine($"the overridden method: {Tags(typeof(Book).GetMethod("Read")!, inherit: true)}");
Console.WriteLine($"a method of an interface: {Tags(typeof(Book).GetMethod("Lend")!, inherit: true)}");

// For properties, two methods with nearly the same name give different answers
PropertyInfo title = typeof(Book).GetProperty("Title")!;
Console.WriteLine($"the property, member of PropertyInfo: {title.GetCustomAttributes(typeof(TagAttribute), inherit: true).Length}");
Console.WriteLine($"the property, extension method:       {title.GetCustomAttributes<TagAttribute>(inherit: true).Count()}");

try
{
    typeof(Book).GetCustomAttribute<TagAttribute>();
}
catch (AmbiguousMatchException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static string Tags(MemberInfo member, bool inherit)
{
    string[] tags = [.. member.GetCustomAttributes<TagAttribute>(inherit).Select(tag => tag.Text)];
    bool secret = member.IsDefined(typeof(SecretAttribute), inherit);
    return $"[{string.Join(", ", tags)}]{(secret ? " secret" : "")}";
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true)]                    // Inherited is true unless you say otherwise
class TagAttribute(string text) : Attribute { public string Text => text; }

[AttributeUsage(AttributeTargets.All, Inherited = false)]
class SecretAttribute : Attribute;

interface ILendable { [Tag("lending")] void Lend(); }

[Tag("printed"), Secret]
class Publication
{
    [Tag("name")] public virtual string Title => "";
    [Tag("slow"), Secret] public virtual void Read() { }
}

[Tag("bound"), Tag("heavy")]
class Book : Publication, ILendable
{
    public override string Title => "Dune";
    public override void Read() { }
    public void Lend() { }
}
