// Listing 47.41: reflection that survives publishing
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

Console.WriteLine(Describe(new Book("Dune", 1965)));
Console.WriteLine(Describe(new Magazine("Clouds", 7)));
Console.WriteLine(Names(typeof(Report)));
Console.WriteLine($"{Create<Report>().Text}");
Console.WriteLine($"{Sizes.Of(typeof(DayOfWeek))}");

// What is needed is written at the type parameter, and the compiler keeps it for every T that is used
static string Describe<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T>(T value) =>
    string.Join(", ", typeof(T).GetProperties().Select(property => $"{property.Name} = {property.GetValue(value)}"));

// The same for a parameter of the type Type
static string Names([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type type) =>
    string.Join(", ", type.GetProperties().Select(property => property.Name));

static T Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>() => Activator.CreateInstance<T>();

record Book(string Title, int Year);
record Magazine(string Title, int Issue);
class Report { public string Text => "everything is fine"; }

static class Sizes
{
    // Two ways, and the program chooses one that works where it runs
    public static string Of(Type type) => RuntimeFeature.IsDynamicCodeSupported ? Exactly(type) : $"{type.Name}: not known here";

    [RequiresDynamicCode("Makes a generic method for a type that is known only at run time.")]
    private static string Exactly(Type type) =>
        $"{type.Name}: {typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!.MakeGenericMethod(type).Invoke(null, null)} bytes";
}
