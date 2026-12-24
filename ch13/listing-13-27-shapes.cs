// The included file of Listing 13.27
class Rectangle
{
    private readonly int width;
    private readonly int height;

    public Rectangle(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    public string Describe() => new Helper().Format(width, height);
}

file class Helper                                   // another Helper, visible only in this file
{
    public string Format(int width, int height) =>
        $"{width} x {height}, area {width * height}";
}
