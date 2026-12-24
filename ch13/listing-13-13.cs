// Listing 13.13: passing references to methods: changing the object vs replacing the reference
Box box = new Box(1);

ChangeObject(box);
Console.WriteLine($"after ChangeObject:       {box.Value}");

ReplaceReference(box);
Console.WriteLine($"after ReplaceReference:   {box.Value}");

ReplaceByRef(ref box);
Console.WriteLine($"after ReplaceByRef:       {box.Value}");

Box[] boxes = [new Box(1), new Box(2)];
foreach (Box b in boxes)
{
    b.Value *= 10;                                  // b is read-only, but the object it refers to is not
}
Console.WriteLine($"after the foreach loop:   {boxes[0].Value}, {boxes[1].Value}");

static void ChangeObject(Box target)
{
    target.Value = 2;                               // the caller's object changes
}

static void ReplaceReference(Box target)
{
    target = new Box(3);                            // only the parameter now refers to a new object
    target.Value = 4;
}

static void ReplaceByRef(ref Box target)
{
    target = new Box(5);                            // the caller's variable now refers to the new object
}

class Box
{
    public int Value;

    public Box(int value)
    {
        Value = value;
    }
}
