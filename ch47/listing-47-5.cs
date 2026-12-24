// Listing 47.5: what kind of type is it?
using System.Runtime.CompilerServices;

Type[] types =
[
    typeof(Book), typeof(Loan), typeof(Publication), typeof(Tools), typeof(ILendable), typeof(Genre),
    typeof(Money), typeof(View), typeof(Answer), typeof(Printer), typeof(int[]), typeof(List<int>), typeof(List<>),
];
foreach (Type type in types)
{
    Console.WriteLine($"{type.Name,-12} {Kind(type),-22} base: {type.BaseType?.Name ?? "none"}");
}

static string Kind(Type type) => type switch
{
    { IsArray: true } => "array",
    { IsInterface: true } => "interface",
    { IsEnum: true } => "enum",
    { IsValueType: true } when type.IsAssignableTo(typeof(IUnion)) => "union",
    { IsValueType: true, IsByRefLike: true } => "ref struct",
    { IsValueType: true } => "struct",
    _ when type.IsSubclassOf(typeof(Delegate)) => "delegate",
    { IsAbstract: true, IsSealed: true } => "static class",
    _ when type.IsDefined(typeof(IsClosedTypeAttribute), inherit: false) => "closed class",
    { IsAbstract: true } => "abstract class",
    { IsSealed: true } => "sealed class",
    { ContainsGenericParameters: true } => "class, still open",
    _ => "class",
};

class Book;
sealed record Loan(string Title);
closed record Publication;
static class Tools;
interface ILendable;
enum Genre { Novel, Poetry }
readonly record struct Money(decimal Amount);
ref struct View;
union Answer(Loan, string);
delegate void Printer(string text);
