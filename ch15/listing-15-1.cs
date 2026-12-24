// Listing 15.1: instance fields belong to an object, a static field to the class
Ticket first = new Ticket("concert");
Ticket second = new Ticket("theatre");
Ticket third = new Ticket("concert");

Console.WriteLine(first.Describe());
Console.WriteLine(second.Describe());
Console.WriteLine(third.Describe());
Console.WriteLine($"tickets issued: {Ticket.Issued}");

Ticket.Reset();
Ticket fourth = new Ticket("museum");
Console.WriteLine($"after Reset: {fourth.Describe()}, issued: {Ticket.Issued}");
Console.WriteLine($"the first ticket keeps its number: {first.Describe()}");

class Ticket
{
    private static int issued;                      // one variable for the whole class

    private readonly int number;                    // one variable in every object
    private readonly string show;

    public Ticket(string show)
    {
        issued++;                                   // the shared counter
        number = issued;                            // this object's own copy of the value
        this.show = show;
    }

    public static int Issued => issued;             // a static property

    public static void Reset() => issued = 0;       // a static method

    public string Describe() => $"#{number} {show} (of {issued})";
}
