// Listing 29.6: generic delegate types and the constraint where T : Delegate
Producer<string> greeting = Hello;
Producer<int> answer = FortyTwo;
Console.WriteLine($"{greeting()} {answer()}");

Mapper<string, int> length = LengthOf;          // T is string, TResult is int
Mapper<int, string> stars = Stars;
Console.WriteLine($"{length("Walden")} {stars(3)}");
Console.WriteLine($"Mapper<string, int> is {length.GetType()}");

Alert? alerts = Combine<Alert>(Beep, Flash);    // the result keeps the type Alert
alerts?.Invoke("due tomorrow");
Console.WriteLine($"Combine returned an {alerts?.GetType().Name} with {alerts?.GetInvocationList().Length} methods");

static T? Combine<T>(T first, T second) where T : Delegate =>
    (T?)Delegate.Combine(first, second);        // Delegate.Combine works on the base type

static string Hello() => "hello";
static int FortyTwo() => 42;
static int LengthOf(string text) => text.Length;
static string Stars(int count) => new('*', count);
static void Beep(string message) => Console.WriteLine($"  beep: {message}");
static void Flash(string message) => Console.WriteLine($"  flash: {message}");

delegate T Producer<T>();
delegate TResult Mapper<T, TResult>(T value);
delegate void Alert(string message);
