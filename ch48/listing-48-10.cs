// Listing 48.10: #if around parts of a statement
using System.Runtime.CompilerServices;

string[] shelves =
[
    "Fiction",
    "Poetry",
#if DEBUG
    "Test shelf",
#endif
];
Console.WriteLine(string.Join(", ", shelves));

int days = 14
#if DEBUG
    * 0
#endif
    + 7;
Console.WriteLine($"a loan lasts {days} days");
Report("the desk is open");

static void Report(string text
#if DEBUG
    , [CallerLineNumber] int line = 0
#endif
    )
{
#if DEBUG
    Console.Write($"line {line}: ");
#endif
    Console.WriteLine(text);
}
