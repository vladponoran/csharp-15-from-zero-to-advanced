#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.15: a method as it was declared
using System.Reflection;
using System.Runtime.CompilerServices;

const BindingFlags Declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
foreach (MethodInfo method in typeof(Desk).GetMethods(Declared))
{
    Console.WriteLine(Signature(method));
}

static string Signature(MethodInfo method)
{
    var nulls = new NullabilityInfoContext();
    IEnumerable<string> parameters = method.GetParameters().Select(p => $"{Before(p)}{Name(p.ParameterType)}{Mark(nulls.Create(p))} {p.Name}{After(p)}");
    string generic = method.IsGenericMethod ? $"<{string.Join(", ", method.GetGenericArguments().Select(Name))}>" : "";
    return $"{(method.IsStatic ? "static " : "")}{Name(method.ReturnType)}{Mark(nulls.Create(method.ReturnParameter))} {method.Name}{generic}({string.Join(", ", parameters)})";
}

static string Before(ParameterInfo parameter) =>
    parameter.IsDefined(typeof(ParamArrayAttribute)) || parameter.IsDefined(typeof(ParamCollectionAttribute)) ? "params "
    : !parameter.ParameterType.IsByRef ? ""
    : parameter.IsOut ? "out "
    : parameter.IsIn ? "in "
    : "ref ";

static string After(ParameterInfo parameter) => !parameter.HasDefaultValue ? "" : parameter.DefaultValue switch
{
    null => parameter.ParameterType.IsValueType ? " = default" : " = null",
    string text => $" = \"{text}\"",
    var value => $" = {value}",
};

// Only for references: int? is a type of its own, and a T without constraints may be anything
static string Mark(NullabilityInfo info) =>
    info is { ReadState: NullabilityState.Nullable, Type: { IsValueType: false, IsGenericParameter: false } } ? "?" : "";

static string Name(Type type) => type switch
{
    { IsByRef: true } => Name(type.GetElementType()!),         // string& for ref, out and in
    { IsGenericType: true } => $"{type.Name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(Name))}>",
    _ => type.Name,
};

class Desk
{
    public string? Find(string isbn, string? language = null) => null;
    public bool TryFind(string isbn, out string title) { title = ""; return false; }
    public static void Swap(ref int left, ref int right) { }
    public static decimal Total(in decimal start, params decimal[] fees) => start;
    public static int Count(params ReadOnlySpan<string> titles) => titles.Length;
    public void Close(DateOnly day = default, string reason = "holiday", int hour = 17) { }
    public T Choose<T>(IReadOnlyList<T> items) => items[0];
}
