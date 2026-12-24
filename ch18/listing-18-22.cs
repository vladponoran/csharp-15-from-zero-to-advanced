// Listing 18.22: what the compiler refuses in classes that implement static abstract members
interface IUnit
{
    static abstract string Symbol { get; }
    static abstract double ToMeters(double value);
    string Describe();
}

class Meter : IUnit
{
    public string Symbol => "m";                        // must be static
    public static double ToMeters(double value) => value;
    public static string Describe() => "meter";         // and this one must not be
}

class Foot : IUnit                                      // forgets ToMeters
{
    public static string Symbol => "ft";
    public string Describe() => "foot";
}
