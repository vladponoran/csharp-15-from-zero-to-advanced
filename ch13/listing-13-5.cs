// Listing 13.5: field initializers, readonly fields, and calling a method through null
Ticket a = new Ticket();
Ticket b = new Ticket();
Console.WriteLine($"a: {a.Describe()}");
Console.WriteLine($"b: {b.Describe()}");
a.Use();
a.Use();
Console.WriteLine($"a after two uses: {a.Describe()}");
Console.WriteLine($"b is unchanged: {b.Describe()}");
a.Use();
try
{
    a.Use();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"fourth use: {e.Message}");
}

Ticket? missing = null;
try
{
    missing!.Describe();                            // ! silences the warning, not the exception
}
catch (NullReferenceException)
{
    Console.WriteLine("calling an instance method through null throws NullReferenceException");
}

class Ticket
{
    private readonly int maxUses = 3;               // readonly: set here or in a constructor only
    private int uses;
    private readonly string[] log = new string[3];  // every Ticket gets its own array; the elements can change

    public void Use()
    {
        if (uses == maxUses)
        {
            throw new InvalidOperationException("The ticket has no uses left.");
        }
        log[uses] = $"use {uses + 1}";
        uses++;
    }

    public string Describe()
    {
        string history = string.Join(", ", log[..uses]);
        return $"{uses}/{maxUses} uses [{history}]";
    }
}
