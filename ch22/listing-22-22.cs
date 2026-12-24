// Listing 22.22: null inside a union
Pet empty = default;
try
{
    Console.WriteLine(Name(empty));
}
catch (System.Runtime.CompilerServices.SwitchExpressionException e)
{
    Console.WriteLine($"Name(default): {e.Message}");
}
Console.WriteLine($"SafeName(default): {SafeName(empty)}");

Pet? maybe = null;                                  // a nullable union: Nullable<Pet>
Console.WriteLine($"Describe(null): {Describe(maybe)}");
Console.WriteLine($"Describe(Tom): {Describe(new Cat("Tom"))}");
Pet? emptyInside = default(Pet);                    // a Pet? that has a value: an empty Pet
Console.WriteLine($"Describe(empty Pet): {Describe(emptyInside)}, HasValue: {emptyInside.HasValue}");

Owner owner = (string?)null;                        // a case type that admits null
try
{
    Console.WriteLine($"Who(null): {Who(owner)}");
}
catch (System.Runtime.CompilerServices.SwitchExpressionException e)
{
    Console.WriteLine($"Who(null): {e.GetType().Name}");
}

Pet checkedPet = new Dog("Rex");
if (checkedPet is null)                             // after this test, null is "possible"
{
    Console.WriteLine("no pet");
}
string afterTest = checkedPet switch                // CS8655
{
    Cat cat => cat.Name,
    Dog dog => dog.Name,
};
Console.WriteLine($"afterTest: {afterTest}");

static string Name(Pet pet) => pet switch           // no warning: the cases are not nullable
{
    Cat cat => cat.Name,
    Dog dog => dog.Name,
};

static string SafeName(Pet pet) => pet switch
{
    Cat cat => cat.Name,
    Dog dog => dog.Name,
    null => "(no pet)",                             // matches a union whose Value is null
};

static string Describe(Pet? pet) => pet switch
{
    Cat cat => $"cat {cat.Name}",
    Dog dog => $"dog {dog.Name}",
    null => "nobody",                               // no Pet at all, or an empty Pet
};

static string Who(Owner owner) => owner switch      // CS8655: string? can be null
{
    string name => name,
    int id => $"member #{id}",
};

union Pet(Cat, Dog);
union Owner(string?, int);

record class Cat(string Name);
record class Dog(string Name);
