// Listing 30.6: the exact rules of subscribing and unsubscribing
var bell = new Bell();
EventHandler loud = (s, e) => Console.WriteLine("  loud");

bell.Rang += Quiet;
bell.Rang += Quiet;                                // the same method twice: it runs twice
bell.Rang += loud;
Console.WriteLine($"{bell.Count} listeners:");
bell.Ring();

bell.Rang -= Quiet;                                // removes one of the two
bell.Rang -= (s, e) => Console.WriteLine("  loud");    // a new lambda: equal to nothing, removes nothing
bell.Rang -= Unknown;                              // never added: no error
Console.WriteLine($"{bell.Count} listeners:");
bell.Ring();

bell.Rang -= loud;                                 // the delegate kept in a variable: removed
bell.Rang -= Quiet;
Console.WriteLine($"{bell.Count} listeners, field is null: {bell.IsEmpty}");
bell.Ring();                                       // ?.Invoke: nothing happens

// Changes made by a listener while the event is being raised
EventHandler late = (s, e) => Console.WriteLine("  late (added during the raise)");
EventHandler second = (s, e) => Console.WriteLine("  second");
EventHandler first = null!;
first = (s, e) =>
{
    Console.WriteLine("  first: removes second and itself, adds late");
    bell.Rang -= second;
    bell.Rang -= first;
    bell.Rang += late;
};
bell.Rang += first;
bell.Rang += second;
Console.WriteLine("raise 1:");
bell.Ring();
Console.WriteLine("raise 2:");
bell.Ring();

static void Quiet(object? sender, EventArgs e) => Console.WriteLine("  quiet");
static void Unknown(object? sender, EventArgs e) { }

sealed class Bell
{
    public event EventHandler? Rang;
    public int Count => Rang?.GetInvocationList().Length ?? 0;
    public bool IsEmpty => Rang is null;
    public void Ring() => Rang?.Invoke(this, EventArgs.Empty);
}
