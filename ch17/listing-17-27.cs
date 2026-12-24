// Listing 17.27: A closed hierarchy inside a closed hierarchy
Shape[] shapes = [new Circle(), new Triangle(), new Quadrilateral(), new Square()];
foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape.GetType().Name,-14} detailed: {Detailed(shape),-22} coarse: {Coarse(shape)}");
}

// Exhaustive: Circle, and every kind of Polygon (Triangle, Quadrilateral and its derived classes)
static string Detailed(Shape shape) => shape switch
{
    Circle => "no corners",
    Triangle => "3 corners",
    Square => "4 equal sides",           // before Quadrilateral, which also matches squares
    Quadrilateral => "4 corners",
};

// Also exhaustive: one arm for the whole closed Polygon branch
static string Coarse(Shape shape) => shape switch
{
    Circle => "curve",
    Polygon => "straight sides",
};

closed class Shape { }

sealed class Circle : Shape { }

closed class Polygon : Shape { }         // closed again: its derived classes are known too

sealed class Triangle : Polygon { }

class Quadrilateral : Polygon { }        // not sealed, not closed: open to further derivation

class Square : Quadrilateral { }
