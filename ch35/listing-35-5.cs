// Listing 35.5: what the compiler refuses in list patterns (build only)
IEnumerable<int> sequence = [1, 2, 3];
bool a = sequence is [1, ..];                // CS8985 + CS0021: no Count, no indexer
HashSet<int> set = [1, 2];
bool b = set is [_, _];                      // CS0021: a Count, but no indexer
object boxed = new[] { 1, 2 };
bool c = boxed is [1, 2];                    // CS8985 + CS0021: object is not a list
int[] numbers = [1, 2, 3];
bool d = numbers is [1, .., 2, ..];          // CS8980: only one slice
bool e = numbers is .. var all;              // CS8980: a slice outside a list pattern
bool f = numbers is [1, .. 2];               // CS0029: the slice is an int[], not an int
bool g = numbers is { Length: < 0 };         // CS8518: a length is never negative
bool h = numbers is [_, _] and [_];          // CS8518: two lengths at once
string text = "abc";
bool i = text is ["a", ..];                  // CS0029: the elements of a string are chars
var counted = new CountedOnly();
bool j = counted is [_, ..];                 // allowed: no slice is taken
bool k = counted is [_, .. var rest];        // CS1503: no way to take a slice
int[,] grid = new int[2, 2];
bool l = grid is [_, ..];                    // CS0022: a two-dimensional array needs two indices
Pair pair = new int[] { 1, 2 };
bool m = pair is [1, 2];                     // CS8985 + CS0021: the union is not a list
bool n = pair is int[] [1, 2];               // CS8121 + CS0270: read as the array type int[][1, 2]

sealed class CountedOnly
{
    public int Count => 2;
    public int this[int index] => index;
}
union Pair(int[], string);
