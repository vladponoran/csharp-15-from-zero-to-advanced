// Listing 19.1: the same type declared as a class and as a struct
PointClass c1 = new PointClass(1, 2);
PointClass c2 = c1;                       // copies the reference: one object
c2.X = 10;
Console.WriteLine($"class:  c1 = {c1.X}, {c1.Y}   c2 = {c2.X}, {c2.Y}");

PointStruct s1 = new PointStruct(1, 2);
PointStruct s2 = s1;                      // copies the value: two points
s2.X = 10;
Console.WriteLine($"struct: s1 = {s1.X}, {s1.Y}   s2 = {s2.X}, {s2.Y}");

MoveClass(c1);
MoveStruct(s1);
Console.WriteLine($"after the calls: c1.X = {c1.X}, s1.X = {s1.X}");

PointStruct origin = MakeOrigin();
origin.Y = 5;                             // changes the caller's copy only
Console.WriteLine($"origin = {origin.X}, {origin.Y}");

PointStruct[] path = [new PointStruct(0, 0), new PointStruct(3, 4)];
PointStruct taken = path[0];              // a copy of the element
taken.X = 99;
path[1].X = 99;                           // the element itself
Console.WriteLine($"path[0] = {path[0].X}, {path[0].Y}   path[1] = {path[1].X}, {path[1].Y}");

ref PointStruct last = ref path[1];       // an alias, not a copy (section 9.3)
last.Y = -1;
Console.WriteLine($"path[1] = {path[1].X}, {path[1].Y}");

static void MoveClass(PointClass p) => p.X += 100;

static void MoveStruct(PointStruct p)
{
    p.X += 100;
    Console.WriteLine($"inside MoveStruct: p.X = {p.X}");
}

static PointStruct MakeOrigin() => new PointStruct(0, 0);

class PointClass
{
    public int X;
    public int Y;

    public PointClass(int x, int y)
    {
        X = x;
        Y = y;
    }
}

struct PointStruct
{
    public int X;
    public int Y;

    public PointStruct(int x, int y)
    {
        X = x;
        Y = y;
    }
}
