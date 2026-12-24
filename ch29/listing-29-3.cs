// Listing 29.3: conversions that the compiler refuses (build only)
Transform t = Double;
Other o = t;                                  // two delegate types are never interchangeable
Transform wrongCount = Add;                   // the parameters must match
Transform wrongReturn = Half;                 // so must the return type
Transform byRef = Increment;                  // ref must match ref
Func<string> fromValue = 5.Describe;          // an extension on a value type cannot be bound

static int Double(int value) => value * 2;
static int Add(int a, int b) => a + b;
static double Half(int value) => value / 2.0;
static int Increment(ref int value) => ++value;

delegate int Transform(int value);
delegate int Other(int value);

static class Extensions
{
    public static string Describe(this int value) => $"the number {value}";
}
