// Listing 21.24: operator declarations that the compiler refuses
Console.WriteLine("never runs");
class Fine
{
    public Fine operator -(Fine a, Fine b) => a;                  // not static
    public static Fine operator +(int a, int b) => new Fine();    // no parameter of type Fine
    public static bool operator ==(Fine a, Fine b) => true;       // no !=
    public static int operator ++(Fine a) => 0;                   // must return Fine
    public static void operator *(Fine a, Fine b) { }             // void
    public static Fine operator checked /(Fine a, Fine b) => a;   // no regular /
    public static void operator +=(int amount) { }                // compound: instance only
    public int operator -=(int amount) => 0;                      // compound: must return void
}
