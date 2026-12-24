// Listing 25.30: generic math that the compiler refuses (build only)
using System.Numerics;

Numbers.Sum(new[] { "Dune", "Emma" });                     // CS0311: string is not an INumber<string>
Numbers.Sum(new INumber<int>[] { 1, 2 });                  // CS8920 and CS0311: an interface is not a number type
INumber<int> five = 5;                                     // compiles: the int is boxed
var ten = five + five;                                     // CS0019: operators need a type parameter

static class Numbers
{
    public static T Sum<T>(T[] values) where T : INumber<T>
    {
        T total = 0;                                       // CS0029: no conversion from int to T
        foreach (T value in values)
        {
            total = total + 1;                             // CS0019: T + int is not defined
        }
        return total;
    }

    public static T Root<T>(T value) where T : INumber<T> => T.Sqrt(value);         // CS0704: INumber has no Sqrt

    public static bool IsNegative<T>(T value) where T : INumberBase<T> => value < T.Zero;   // CS0019: no order
}
