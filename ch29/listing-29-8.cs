// Listing 29.8: variance of delegate types: Func<out TResult>, Action<in T>, and your own
Func<string> makeTitle = MakeTitle;
Func<object> makeAnything = makeTitle;           // covariance: a string IS an object
Console.WriteLine($"makeAnything(): {makeAnything()}, same delegate: {ReferenceEquals(makeTitle, makeAnything)}");

Action<object> printAny = PrintAny;
Action<string> printText = printAny;             // contravariance: whoever accepts any object accepts a string
printText("Walden");

Func<object, string> describe = Describe;
Func<string, object> narrower = describe;        // both at once: wider input, narrower output
Console.WriteLine(narrower("Emma"));

Func<int> makeNumber = MakeNumber;              // fine on its own, but:
// Func<object> boxed = makeNumber;              // CS0029: no variance for value types

Score<Book> scoreBooks = ScoreBook;
Score<Novel> scoreNovels = scoreBooks;           // our own delegate type, declared with in
Console.WriteLine($"score: {scoreNovels(new Novel("Dune", 412))}");

// Variance and multicast: the run-time types must be identical.
Action<string> combined = PrintText;
try
{
    combined += printText;                       // printText is really an Action<object>
}
catch (ArgumentException e)
{
    Console.WriteLine($"+= failed: {e.Message}");
}

static string MakeTitle() => "Middlemarch";
static void PrintAny(object item) => Console.WriteLine($"any: {item}");
static void PrintText(string text) => Console.WriteLine($"text: {text}");
static string Describe(object item) => $"described: {item}";
static int MakeNumber() => 7;
static int ScoreBook(Book book) => book.Pages / 100;

delegate int Score<in T>(T item);                // in: T only appears as a parameter

record Book(string Title, int Pages);
record Novel(string Title, int Pages) : Book(Title, Pages);
