// Listing 47.30: attributes that the compiler writes
using System.Reflection;

Show("closed", typeof(Publication));
Show("required, on the class", typeof(Book));
Show("required, on the property", typeof(Book).GetProperty("Title")!);
Show("an indexer", typeof(Shelf));
Show("a tuple with names", typeof(Shelf).GetMethod("Size")!.ReturnParameter);
Show("async", typeof(Shelf).GetMethod("CleanAsync")!);
Show("yield return", typeof(Shelf).GetMethod("Places")!);
Show("params", typeof(Shelf).GetMethod("Add")!.GetParameters()[0]);
Show("params with a span", typeof(Shelf).GetMethod("AddAll")!.GetParameters()[0]);
Show("ref readonly", typeof(Shelf).GetMethod("Look")!.GetParameters()[0]);
Show("this, old form", typeof(Tools).GetMethod("Shout")!);

Show("union", typeof(Answer));
Show("ref struct", typeof(View));
Show("readonly struct", typeof(Money));

static void Show(string what, ICustomAttributeProvider place)
{
    IEnumerable<CustomAttributeData> attributes = place switch
    {
        MemberInfo member => member.GetCustomAttributesData(),
        ParameterInfo parameter => parameter.GetCustomAttributesData(),
        _ => [],
    };
    // Left out: two for the null checks, one for the debugger, and two that keep old compilers away from new features
    string[] names = [.. attributes.Select(a => a.AttributeType.Name.Replace("Attribute", ""))
        .Where(name => name is not ("Nullable" or "NullableContext" or "DebuggerStepThrough" or "Obsolete" or "CompilerFeatureRequired"))];
    Console.WriteLine($"{what,-26} {string.Join(", ", names)}");
}

closed class Publication;
class Book : Publication { public required string Title { get; init; } }

class Shelf
{
    public string this[int place] => "";
    public (int Rows, int Places) Size() => (4, 25);
    public async Task CleanAsync() => await Task.Yield();
    public IEnumerable<int> Places() { yield return 1; }
    public void Add(params string[] titles) { }
    public void AddAll(params ReadOnlySpan<string> titles) { }
    public void Look(ref readonly Money price) { }
}

static class Tools { public static string Shout(this string text) => text.ToUpperInvariant(); }

union Answer(Book, string);
ref struct View;
readonly struct Money;
