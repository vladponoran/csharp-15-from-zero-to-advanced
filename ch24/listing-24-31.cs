// Listing 24.31: Nullable<T> at run time
int? year = 1854;
int? none = null;

object boxedYear = year;                           // boxes the int inside, not the Nullable<int>
object? boxedNone = none;                          // no box at all: a null reference

Console.WriteLine($"boxed year: {boxedYear.GetType().Name}, boxed none is null: {boxedNone is null}");
Console.WriteLine($"year.GetType(): {year.GetType().Name}");

int? back = (int?)boxedYear;                       // unboxing into int? works
int? backNone = (int?)boxedNone;                   // and so does unboxing null
Console.WriteLine($"back: {back}, backNone has a value: {backNone.HasValue}");

Console.WriteLine($"typeof(int?): {typeof(int?).Name}, underlying: {Nullable.GetUnderlyingType(typeof(int?))!.Name}");
Console.WriteLine($"Shelf<int?> and Shelf<int> are the same type: {typeof(Shelf<int?>) == typeof(Shelf<int>)}");
Console.WriteLine($"Shelf<string?> and Shelf<string> are the same type: {typeof(Shelf<string?>) == typeof(Shelf<string>)}");

class Shelf<T> { }
