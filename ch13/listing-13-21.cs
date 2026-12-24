// Listing 13.21: reference arguments: null, and two parameters that are the same object
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Box[] boxes = new Box[3];
boxes[0] = new Box("A", 5);
boxes[1] = new Box("B", 3);                         // boxes[2] stays null

boxes[0].NaiveMoveAllTo(boxes[1]);
Console.WriteLine($"naive, A to B: {boxes[0].Describe()}, {boxes[1].Describe()}");
boxes[1].NaiveMoveAllTo(boxes[1]);                  // the same box on both sides
Console.WriteLine($"naive, B to B: {boxes[1].Describe()}  <- the items are gone");

Box c = new Box("C", 4);
c.MoveAllTo(c);                                     // the safe version: nothing to do
Console.WriteLine($"safe,  C to C: {c.Describe()}");

try
{
    c.MoveAllTo(boxes[2]);                          // no warning: array elements are not tracked
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"safe,  C to null: {e.GetType().Name}, parameter '{e.ParamName}'");
    Console.WriteLine($"C is unchanged: {c.Describe()}");
}

try
{
    c.NaiveMoveAllTo(boxes[2]);
}
catch (NullReferenceException e)
{
    Console.WriteLine($"naive, C to null: {e.GetType().Name}");
}

class Box
{
    private readonly string label;
    private int count;

    public Box(string label, int count)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        this.label = label;
        this.count = count;
    }

    public void NaiveMoveAllTo(Box target)
    {
        target.count += count;                      // adds to the target...
        count = 0;                                  // ...then empties this box
    }

    public void MoveAllTo(Box target)
    {
        ArgumentNullException.ThrowIfNull(target);  // reject null before changing anything
        if (target == this)                         // same object: moving to itself changes nothing
        {
            return;
        }
        target.count += count;
        count = 0;
    }

    public string Describe() => $"{label}={count}";
}
