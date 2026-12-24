// Listing 13.22: what the compiler refuses in access to members
Safe safe = new Safe();
safe.code = 1234;                                   // CS0122: private
safe.Check();                                       // CS0122: private by default
Safe.Lock part = new Safe.Lock();                   // CS0122: a nested class is private by default
safe.Open(1234);                                    // allowed: public

class Safe
{
    private int code = 1111;
    void Check() { }                                // no modifier: private

    class Lock                                      // no modifier: private
    {
    }

    public void Open(int attempt)
    {
        Check();                                    // private members are accessible inside the class
        Lock inner = new Lock();
        Console.WriteLine(attempt == code ? $"open {inner}" : "wrong code");
    }
}
