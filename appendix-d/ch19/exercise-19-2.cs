// Exercise 19.2: predict the output
Box box = new Box();
box.Size.Grow();
Console.WriteLine(box.Size.Value);

box.Field.Grow();
Console.WriteLine(box.Field.Value);

Size[] sizes = [new Size(), new Size()];
Size first = sizes[0];
first.Grow();
sizes[1].Grow();
Console.WriteLine($"{sizes[0].Value} {sizes[1].Value} {first.Value}");

IGrowable growable = sizes[1];
growable.Grow();
Console.WriteLine($"{sizes[1].Value} {((Size)growable).Value}");

object boxed = growable;
((IGrowable)boxed).Grow();
Console.WriteLine(((Size)growable).Value);

GrowTwice(sizes[1]);
GrowTwiceRef(ref sizes[1]);
Console.WriteLine(sizes[1].Value);

static void GrowTwice<T>(T item) where T : IGrowable
{
    item.Grow();
    item.Grow();
}

static void GrowTwiceRef<T>(ref T item) where T : IGrowable
{
    item.Grow();
    item.Grow();
}

interface IGrowable
{
    void Grow();
}

struct Size : IGrowable
{
    public int Value;

    public void Grow() => Value++;
}

class Box
{
    public Size Size { get; set; }
    public Size Field;
}
