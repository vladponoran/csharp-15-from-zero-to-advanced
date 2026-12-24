// Listing 26.8: what a list refuses: changing a copy, and covariance
List<Point> points = [new Point { X = 1, Y = 2 }];
Point[] array = [new Point { X = 1, Y = 2 }];

array[0].X = 10;                 // fine: an array element is a variable
points[0].X = 10;                // error: the indexer returns a copy

Point copy = points[0];
copy.X = 10;                     // changes only the copy
points[0] = copy;                // writes the changed copy back

object[] objectArray = new string[2];                 // arrays are covariant (section 16.4)
List<object> objectList = new List<string>();         // error: List<T> is invariant

struct Point
{
    public int X;
    public int Y;
}
