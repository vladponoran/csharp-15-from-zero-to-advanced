// Listing 35.7: gaps that the compiler finds, and the examples it gives (build only)
#pragma warning disable CS8321                         // the functions are compiled, not called
static string Ratio(double x) => x switch               // CS8509: NaN belongs to no range
{
    < 0 => "negative",
    >= 0 => "not negative",
};
static string Name(string text) => text switch          // CS8509: "" is a constant, not a length
{
    "" => "empty",
    { Length: > 0 } => text,
};
static string Hours(int hour) => hour switch            // CS8509: 24 and above are forgotten
{
    < 0 => "invalid",
    < 12 => "morning",
    >= 12 and < 24 => "afternoon",
};
static string Lights(bool red, bool green) => (red, green) switch   // CS8509: one combination is missing
{
    (true, _) => "stop",
    (false, true) => "go",
};
static string Quadrant(Point p) => p switch             // CS8509: x = 0 is forgotten
{
    (> 0, _) => "right",
    (< 0, _) => "left",
};
static string Size(int[] items) => items switch         // CS8509: arrays with exactly one element
{
    [] => "none",
    [_, _, ..] => "several",
};
static string Voice(IAnimal animal) => animal switch    // CS8509: anybody can implement IAnimal
{
    Cat => "meow",
    Dog => "woof",
};
static string Fur(Mammal mammal) => mammal switch       // CS8509: Mammal is abstract, not closed
{
    Fox => "red",
    Wolf => "grey",
};
static string Stars(int? rating) => rating switch       // CS8655: only null is left
{
    < 3 => "poor",
    >= 3 => "good",
};
static string Pages(Book book) => book switch           // CS8846: the only arm for long books has a when
{
    { Pages: <= 500 } => "short",
    { Pages: > 500 } when book.Title.Length > 3 => "long",
};

Console.WriteLine("built");

record Point(int X, int Y);
record Book(string Title, int Pages);
interface IAnimal;
record Cat : IAnimal;
record Dog : IAnimal;
abstract record Mammal;
record Fox : Mammal;
record Wolf : Mammal;
