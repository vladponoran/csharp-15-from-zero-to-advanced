// Listing 17.28: A derived class that outside code cannot name defeats exhaustiveness
Shape[] shapes = [new Circle(), new Square(), Shape.Empty];
foreach (Shape shape in shapes)
{
    try
    {
        Console.WriteLine($"{shape.GetType().Name,-6} {Name(shape)}");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"{shape.GetType().Name,-6} {e.GetType().Name}");
    }
}

// Circle and Square are all the classes that this code can see, yet: warning CS8509
static string Name(Shape shape) => shape switch
{
    Circle => "circle",
    Square => "square",
};

closed class Shape
{
    // A third direct derived class, private: only Shape's own code can name it
    private sealed class Blank : Shape { }

    public static Shape Empty { get; } = new Blank();
}

sealed class Circle : Shape { }

sealed class Square : Shape { }
