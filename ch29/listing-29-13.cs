// Listing 29.13: what the compiler refuses in lambdas (build only)
var identity = x => x;                                   // no parameter type to start from
var print = Console.WriteLine;                           // too many overloads to choose from
var unclear = (bool b) => { if (b) return 1; return "one"; };   // no best common type
Func<int, int, int> add = (int x, int y = 1) => x + y;   // the default is lost: only a warning
var greet = (string name, int times = 1) => name;
greet(times: 2, name: "Ana");                            // parameter names are not part of the type

outer:
for (int i = 0; i < 3; i++)
{
    Action stop = () => { break outer; };                // a lambda is a separate function
}

Func<IEnumerable<int>> numbers = () => { yield return 1; };   // a lambda cannot be an iterator
