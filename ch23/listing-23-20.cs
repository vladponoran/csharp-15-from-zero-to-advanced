// Listing 23.20: misuses of the receiver (build only)
Console.WriteLine("ok".Length);

static class Refused
{
    extension(string text)
    {
        public static string First() => text;               // CS9347: static member uses the receiver
        public string Self => this.ToString();               // CS0027: no this in an extension member
        public int Length2 => Length;                        // CS0103: members of string need text.
    }

}
