// Listing 25.4: the new() constraint
Card[] cards = Factory.Many<Card>(3);                  // three separate objects
cards[0].Holder = "Ada";
Console.WriteLine($"cards: {cards[0].Holder}, {cards[1].Holder}, {cards[2].Holder}; created {Card.Created}");

Card shared = new Card();
Card[] copies = [shared, shared, shared];              // one object, three references
copies[0].Holder = "Grace";
Console.WriteLine($"copies: {copies[0].Holder}, {copies[1].Holder}, {copies[2].Holder}");

Counter made = Factory.Create<Counter>();               // new T() runs the parameterless constructor
Counter blank = default;                                // default does not
Console.WriteLine($"Create<Counter>(): {made.Start}, default: {blank.Start}");
Console.WriteLine($"Create<int>(): {Factory.Create<int>()}, Create<DateOnly>(): {Factory.Create<DateOnly>():yyyy-MM-dd}");

static class Factory
{
    public static T Create<T>() where T : new() => new T();

    public static T[] Many<T>(int count) where T : new()
    {
        var result = new T[count];
        for (int i = 0; i < count; i++)
        {
            result[i] = new T();                         // a new object for every element
        }
        return result;
    }
}

class Card
{
    public static int Created { get; private set; }
    public Card() => Created++;
    public string Holder { get; set; } = "(nobody)";
}

struct Counter
{
    public Counter() => Start = 100;                    // a parameterless constructor (section 19.1)
    public int Start { get; }
}
