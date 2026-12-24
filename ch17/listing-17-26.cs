// Listing 17.26: If chains and discard arms hide a forgotten class; only an exhaustive switch reports it
Shape[] shapes = [new Circle(), new Square(), new Triangle()];
foreach (Shape shape in shapes)
{
    string checkedResult;
    try
    {
        checkedResult = Corners(shape).ToString();
    }
    catch (InvalidOperationException e)
    {
        checkedResult = e.GetType().Name;
    }
    Console.WriteLine($"{shape.GetType().Name,-9} if: {CornersWithIf(shape),2}   discard: {CornersWithDiscard(shape),2}   " +
        $"exhaustive: {checkedResult}");
}

// No warning, although Triangle is forgotten: the compiler does not analyze if chains
static int CornersWithIf(Shape shape)
{
    if (shape is Circle)
    {
        return 0;
    }
    if (shape is Square)
    {
        return 4;
    }
    return -1;                      // required by the compiler, reached by every forgotten class
}

// No warning either: the discard arm handles every forgotten class
static int CornersWithDiscard(Shape shape) => shape switch
{
    Circle => 0,
    Square => 4,
    _ => -1,
};

// The same mistake without a discard arm: warning CS8509 names Triangle
static int Corners(Shape shape) => shape switch
{
    Circle => 0,
    Square => 4,
};

closed class Shape { }
sealed class Circle : Shape { }
sealed class Square : Shape { }
sealed class Triangle : Shape { }
