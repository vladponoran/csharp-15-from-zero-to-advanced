// Listing 48.28: #line changes what the compiler believes about its position
using System.Runtime.CompilerServices;

Where();
#line 200 "loans.template"
Where();
Where();
#line default
Where();
#line (12, 9) - (12, 30) "letter.template"
Where(); Where();
#line default

try
{
    Fine(-1);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.StackTrace);
}

static decimal Fine(int days)
{
#line 3 "fines.rules"
    if (days < 0) throw new ArgumentException("negative");
#line default
    return days * 0.25m;
}

static void Where([CallerFilePath] string file = "", [CallerLineNumber] int line = 0) =>
    Console.WriteLine($"{Path.GetFileName(file)}, line {line}");
