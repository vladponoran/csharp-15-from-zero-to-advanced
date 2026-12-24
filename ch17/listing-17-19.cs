// Listing 17.19: What the compiler refuses with abstract classes (build only)
class Plain
{
    public abstract void Archive();                       // CS0513: the class is not abstract
}

abstract class Shape
{
    public abstract double Area() { return 0; }           // CS0500: an abstract member has no body
    public double Perimeter();                            // CS0501: a non-abstract member needs one
    public virtual abstract string Name { get; }          // CS0503: abstract is already virtual
    private abstract void Check();                        // CS0621: abstract members cannot be private
    public static abstract Shape Unit();                  // CS0112: static abstract (only in interfaces)
}

abstract class Figure
{
    public abstract double Area();
    public abstract string Name { get; }
    public abstract override string ToString();           // derived classes must write their own ToString
}

class Square : Figure                                     // CS0534 three times: Area, Name.get, ToString
{
}

abstract class Polygon : Figure                           // allowed: an abstract class may leave them abstract
{
    public override string Name => "polygon";
}

abstract sealed class Settings { }                        // CS0418: abstract and sealed
abstract static class Helpers { }                         // CS0418: abstract and static
