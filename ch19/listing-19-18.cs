// Listing 19.18: where boxing hides: bytes allocated per operation
const int Repeat = 10_000;

int number = 42;
Point point = new Point(1, 2);
Color color = Color.Green;
int? maybe = 5;
object? keep = null;
string text = "";
bool flag = false;
double area = 0;
int sum = 0;
long before;

Console.WriteLine("operation                     bytes");
before = Allocated();
for (int i = 0; i < Repeat; i++) { keep = number; }
Show("object o = number", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { keep = point; }
Show("object o = point", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { area += AreaOf(point); }
Show("AreaOf(IShape)", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { area += AreaOfGeneric(point); }
Show("AreaOfGeneric<T>(T)", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { text = string.Format("{0}", number); }
Show("string.Format", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { text = string.Format("{0}{1}{2}{3}", number, number, number, number); }
Show("string.Format, 4 values", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { text = $"{number}"; }
Show("$\"{number}\"", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { text = "n" + number; }
Show("\"n\" + number", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { keep = number.GetType(); }
Show("number.GetType()", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { sum += number.GetHashCode(); }
Show("number.GetHashCode()", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { text = point.ToString()!; }
Show("point.ToString()", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { sum += point.GetHashCode(); }
Show("point.GetHashCode()", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { flag = point.Equals(point); }
Show("point.Equals(point)", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { text = color.ToString(); }
Show("color.ToString()", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { flag = color.Equals(Color.Green); }
Show("color.Equals(Color.Green)", before);
before = Allocated();
for (int i = 0; i < Repeat; i++) { keep = maybe; }
Show("object o = maybe", before);
object boxed = number;
before = Allocated();
for (int i = 0; i < Repeat; i++) { sum += (int)boxed; }
Show("(int)boxed", before);

GC.KeepAlive(keep);
Console.WriteLine($"(checks: {text.Length} {flag} {area} {sum != 0})");

static double AreaOf(IShape shape) => shape.Area();

static double AreaOfGeneric<T>(T shape) where T : IShape => shape.Area();

static long Allocated() => GC.GetAllocatedBytesForCurrentThread();

static void Show(string operation, long before)
{
    double perCall = (Allocated() - before) / (double)Repeat;
    Console.WriteLine($"{operation,-28}{perCall,6:0}");
}

interface IShape
{
    double Area();
}

struct Point(int x, int y) : IShape
{
    public int X = x;
    public int Y = y;

    public double Area() => 0;
}

enum Color
{
    Red,
    Green
}
