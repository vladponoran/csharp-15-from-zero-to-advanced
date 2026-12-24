namespace Shapes;

// Thrown for any shape that cannot be created: bad text, a bad number or an impossible triangle
public class ShapeException : Exception
{
    public ShapeException() { }

    public ShapeException(string message) : base(message) { }

    public ShapeException(string message, Exception innerException) : base(message, innerException) { }
}
