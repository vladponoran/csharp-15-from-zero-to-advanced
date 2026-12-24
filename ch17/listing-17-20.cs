// Listing 17.20: Errors in code that uses abstract classes (build only)
Shape shape = new Shape();                  // CS0144: cannot create an instance of an abstract type
Shape other = new();                        // CS0144: not with target-typed new either
Shape circle = new Circle(1.0);             // allowed

abstract class Shape
{
    public abstract double Area();
    public abstract string Name { get; }
}

class Circle : Shape
{
    public Circle(double radius) => Radius = radius;

    public double Radius { get; }

    public override double Area() => Math.PI * Radius * Radius;
    public override string Name => $"circle {base.Name}";      // CS0205: base.Name has no body
}
