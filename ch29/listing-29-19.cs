// Listing 29.19: where captured variables live: the objects behind the lambdas
int fine = 2;
Func<int, int> noCapture = days => days * 3;             // uses only its parameter
Func<int, int> capture = days => days * fine;            // uses the local fine
Func<int, int> noCapture2 = days => days * 4;

Describe("noCapture", noCapture);
Describe("noCapture2", noCapture2);
Describe("capture", capture);
Console.WriteLine($"both non-capturing lambdas share one Target: {ReferenceEquals(noCapture.Target, noCapture2.Target)}");

// A variable declared inside a loop body is a new variable in every iteration: a new object each time.
List<Func<int>> perIteration = [];
for (int i = 0; i < 3; i++)
{
    int copy = i * 10;
    perIteration.Add(() => copy);
}
Console.WriteLine($"targets differ between iterations: {!ReferenceEquals(perIteration[0].Target, perIteration[1].Target)}");

// In an instance method, a lambda that uses only fields captures this.
var desk = new Desk("Main hall");
Func<string> label = desk.MakeLabel();
Describe("label", label);
Console.WriteLine($"Target is the desk itself: {ReferenceEquals(label.Target, desk)}, label(): {label()}");

static void Describe(string name, Delegate d) =>
    Console.WriteLine($"{name,-11}Target type: {d.Target?.GetType().Name,-22} Method: {d.Method.Name}");

sealed class Desk(string room)
{
    private int printed;
    public Func<string> MakeLabel() => () => $"{room} #{++printed}";   // uses fields: captures this
}
