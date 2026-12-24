// Listing 22.12: which constructor a union conversion calls
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

short small = 7;
Number a = 5;              // int: an exact match
Number b = small;          // short: the int constructor is the best one
Number c = 5L;             // long
Number d = 2.5f;           // float: only double accepts it
Number e = 'A';            // char: converts to int, long and double; int is best
Show("5", a);
Show("(short)7", b);
Show("5L", c);
Show("2.5f", d);
Show("'A'", e);

bool whole = true;
Number natural = whole ? 1 : 2.5;           // the conditional has a type of its own: double
Number targeted = whole ? (Number)1 : 2.5;  // with a cast, each branch converts on its own
Show("? 1 : 2.5", natural);
Show("? (Number)1", targeted);

Text t1 = "hello";
Text t2 = null!;           // only string accepts null; the ! silences the warning
Show("\"hello\"", t1);
Console.WriteLine($"null: Value is null: {t2.Value is null}");

// IUnion accepts any union; passing one boxes it
static void Show(string source, IUnion value) =>
    Console.WriteLine($"{source,-11} -> {value.Value} ({value.Value?.GetType().Name})");

union Number(int, long, double);
union Text(int, string);
