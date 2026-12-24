// Listing 28.8: a struct enumerator is a mutable value, and copies do not share its position
List<string> titles = ["Dune", "Emma", "Walden"];

List<string>.Enumerator e = titles.GetEnumerator();
e.MoveNext();
List<string>.Enumerator copy = e;                     // a copy of the struct, position included
copy.MoveNext();
Console.WriteLine($"e is on {e.Current}, copy is on {copy.Current}");

AdvanceCopy(e);                                       // the method advances its own copy
Console.WriteLine($"after AdvanceCopy(e):  e is on {e.Current}");
AdvanceOriginal(ref e);                               // ref: the method advances e itself
Console.WriteLine($"after AdvanceOriginal: e is on {e.Current}");

IEnumerator<string> boxed = e;                        // boxing copies the struct into an object
boxed.MoveNext();
Console.WriteLine($"boxed is on {boxed.Current}, e is still on {e.Current}");

var stuck = new Reader(titles, useReadonlyField: true);
var working = new Reader(titles, useReadonlyField: false);
Console.Write("readonly field:  ");
for (int i = 0; i < 4; i++) Console.Write($"[{stuck.Next()}] ");
Console.WriteLine();
Console.Write("ordinary field:  ");
for (int i = 0; i < 4; i++) Console.Write($"[{working.Next()}] ");
Console.WriteLine();

static void AdvanceCopy(List<string>.Enumerator enumerator) => enumerator.MoveNext();
static void AdvanceOriginal(ref List<string>.Enumerator enumerator) => enumerator.MoveNext();

class Reader(List<string> source, bool useReadonlyField)
{
    private readonly List<string>.Enumerator frozen = source.GetEnumerator();
    private List<string>.Enumerator moving = source.GetEnumerator();

    public string Next()
    {
        if (useReadonlyField)
        {
            // MoveNext runs on a defensive copy of the readonly field, so the field never moves.
            return frozen.MoveNext() ? frozen.Current ?? "(null)" : "(end)";
        }
        return moving.MoveNext() ? moving.Current : "(end)";
    }
}
