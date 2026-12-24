// Challenge 25: a generic vector
using System.Globalization;
using System.Numerics;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Vector2D<int>[] steps = [new(3, 4), new(-1, 2), new(2, -6)];
Vector2D<double>[] moves = [new(0.5, 1.5), new(1.0, 0.5)];

Vector2D<int> walked = Vectors.Sum(steps);
Console.WriteLine($"int steps:    sum {walked}, first - second {steps[0] - steps[1]}, first * 3 {steps[0] * 3}");
Console.WriteLine($"dot product:  {steps[0].Dot(steps[1])}");
Console.WriteLine($"double moves: sum {Vectors.Sum(moves)}, length {Vectors.Length(Vectors.Sum(moves))}");
Console.WriteLine($"zero: {Vector2D<long>.AdditiveIdentity}, equal: {new Vector2D<int>(1, 2) == new Vector2D<int>(1, 2)}");
// Vectors.Length(walked);                             // error CS0315: int has no IRootFunctions<int>

static class Vectors
{
    public static T Sum<T>(T[] values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
    {
        T total = T.AdditiveIdentity;
        foreach (T value in values)
        {
            total += value;
        }
        return total;
    }

    public static T Length<T>(Vector2D<T> vector) where T : INumber<T>, IRootFunctions<T> =>
        T.Sqrt(vector.Dot(vector));
}

readonly record struct Vector2D<T>(T X, T Y) :
    IAdditionOperators<Vector2D<T>, Vector2D<T>, Vector2D<T>>,
    ISubtractionOperators<Vector2D<T>, Vector2D<T>, Vector2D<T>>,
    IMultiplyOperators<Vector2D<T>, T, Vector2D<T>>,
    IAdditiveIdentity<Vector2D<T>, Vector2D<T>>
    where T : INumber<T>
{
    public static Vector2D<T> AdditiveIdentity => new(T.Zero, T.Zero);

    public static Vector2D<T> operator +(Vector2D<T> left, Vector2D<T> right) => new(left.X + right.X, left.Y + right.Y);

    public static Vector2D<T> operator -(Vector2D<T> left, Vector2D<T> right) => new(left.X - right.X, left.Y - right.Y);

    public static Vector2D<T> operator *(Vector2D<T> vector, T factor) => new(vector.X * factor, vector.Y * factor);

    public T Dot(Vector2D<T> other) => X * other.X + Y * other.Y;

    public override string ToString() => $"({X}, {Y})";
}
