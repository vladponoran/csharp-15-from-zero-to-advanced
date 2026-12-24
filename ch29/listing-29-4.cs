// Listing 29.4: which methods fit a delegate type: variance, overloads, extension methods
Finder find = FindNovel;                      // returns Novel where Book is expected: covariance
Book found = find("Emma");
Console.WriteLine($"found: {found}, runtime type {found.GetType().Name}");

Inspector inspect = DescribeAnything;         // takes object where Novel is passed: contravariance
inspect(new Novel("Dune"));

NumberText forInt = Texts.Describe;           // the compiler picks the overload with an int parameter
WordText forWord = Texts.Describe;            // ... and here the one with a string parameter
Console.WriteLine($"{forInt(7)} / {forWord("seven")}");

Check isShort = "Walden".IsShort;             // an extension method, bound to its first argument
Console.WriteLine($"isShort: {isShort()}, Target: {isShort.Target}, Method: {isShort.Method.Name}");

static Novel FindNovel(string title) => new(title);
static void DescribeAnything(object item) => Console.WriteLine($"an object: {item}");

delegate Book Finder(string title);
delegate void Inspector(Novel novel);
delegate string NumberText(int value);
delegate string WordText(string value);
delegate bool Check();

record Book(string Title);
record Novel(string Title) : Book(Title);

static class Texts
{
    public static string Describe(int number) => $"int {number}";
    public static string Describe(string text) => $"string \"{text}\"";
}

static class TextExtensions
{
    public static bool IsShort(this string text) => text.Length < 8;
}
