// Listing 31.9: queries that the compiler refuses (build only)
int[] numbers = [5, 12, 8, 21];
int n = 0;

var q1 = from n in numbers select n;                           // CS1931: n is already a local variable
var q2 = from x in numbers select x = 0;                       // CS1947: a range variable is read-only
var q3 = from x in numbers select x * 2 into d where x > 5 select d;   // CS0103: x ended at into
var q4 = from x in new Counter() where x > 1 select x;         // CS1936: Counter has Select, not Where
object boxed = numbers;
var q5 = from x in boxed select x;                             // CS1936: object has no query methods

class Counter
{
    public Counter Select(Func<int, int> selector) => this;
}
