// Listing 18.23: static abstract members are reached only through a type parameter
Console.WriteLine(IUnit.Symbol);                // through the interface: no implementation to call
Show<IUnit>();                                  // the interface as the type argument: the same problem
Show<Meter>();                                  // correct
IUnit unit = new Meter();                       // the interface as a variable type: allowed
Console.WriteLine(unit.Symbol);                 // but an instance does not give access to static members

static void Show<T>() where T : IUnit => Console.WriteLine(T.Symbol);

interface IUnit
{
    static abstract string Symbol { get; }
}

class Meter : IUnit
{
    public static string Symbol => "m";
}
