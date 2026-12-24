namespace Shapes;

// The root of the hierarchy. closed: every shape is a Circle, a Rectangle (or Square) or a Triangle,
// and switch expressions over Shape can be exhaustive without a default arm.
public closed class Shape
{
    // Abstract members: each shape must say what it is and compute its own measures
    public abstract string Name { get; }
    public abstract double Area();
    public abstract double Perimeter();

    // A step of the template below that derived classes must provide
    protected abstract string Dimensions();

    // Template method: the same layout for every shape
    public string Describe() =>
        $"{Name,-9} {Dimensions(),-15} area {Area(),7:F2}   perimeter {Perimeter(),6:F2}";

    // sealed: no derived class can change how a shape prints itself
    public sealed override string ToString() => $"{Name} {Dimensions()}";

    // Shared validation for the constructors of the derived classes
    protected static double RequirePositive(double value, string what)
    {
        if (!double.IsFinite(value) || value <= 0)
        {
            throw new ShapeException($"The {what} must be a positive number, not {value}.");
        }
        return value;
    }
}
