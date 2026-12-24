// Listing 25.7: type arguments that break a constraint (build only)
Check.Reference<int>();                                // CS0452: int is not a reference type
Check.Value<string>();                                 // CS0453: string is not a value type
Check.Value<int?>();                                   // CS0453: int? is a value type, but nullable
Check.Creatable<Publication>();                        // CS0310: abstract class
Check.Creatable<Member>();                             // CS0310: no parameterless constructor
Check.Creatable<Secret>();                             // CS0310: the constructor is not public
Check.Raw<Note>();                                     // CS8377: Note contains a reference
Check.Reference<string?>();                            // warning CS8634: class wants non-nullable
Check.NotNull<int?>();                                 // warning CS8714: notnull wants non-nullable

static class Check
{
    public static void Reference<T>() where T : class { }
    public static void Value<T>() where T : struct { }
    public static void Creatable<T>() where T : new() { }
    public static void Raw<T>() where T : unmanaged { }
    public static void NotNull<T>() where T : notnull { }
}

abstract class Publication { }
class Member(string name) { public string Name { get; } = name; }
class Secret { private Secret() { } }
record struct Note(string Text);
