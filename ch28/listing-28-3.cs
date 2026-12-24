// Listing 28.3: what foreach refuses (build only)
using System.Collections;

foreach (int i in 42) { }                          // CS1579: int has no GetEnumerator

foreach (var x in new Half()) { }                  // CS0117, CS0202: the result has no Current

foreach (var x in new Twice()) { }                 // CS1640: IEnumerable<int> and IEnumerable<string>

foreach (var x in null) { }                        // CS0186: null has no type to walk

int[] years = [1965, 1815];
foreach (int year in years)
{
    year = 2000;                                   // CS1656: the iteration variable is read-only
}

class Half
{
    public Half GetEnumerator() => this;
    public bool MoveNext() => false;               // MoveNext alone is not enough
}

class Twice : IEnumerable<int>, IEnumerable<string>
{
    IEnumerator<int> IEnumerable<int>.GetEnumerator() => new List<int>().GetEnumerator();
    IEnumerator<string> IEnumerable<string>.GetEnumerator() => new List<string>().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => new List<int>().GetEnumerator();
}
