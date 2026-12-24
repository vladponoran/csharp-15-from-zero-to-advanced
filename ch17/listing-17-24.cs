// Listing 17.24: What the compiler refuses with closed classes (build only)
Shape shape = new Shape();                    // CS0144: a closed class is abstract
Console.WriteLine($"{Name(new Square())} {Corners(new Circle())}");

static string Name(Shape shape) => shape switch
{
    Circle => "circle",
    Rectangle => "rectangle",
    Square => "square",                       // CS8510: Rectangle already matches every Square
};

static int Corners(Shape shape)               // CS0161: a switch statement is never exhaustive
{
    switch (shape)
    {
        case Circle:
            return 0;
        case Rectangle:
            return 4;
    }
}

closed class Shape { }
class Circle : Shape { }
class Rectangle : Shape { }
class Square : Rectangle { }
