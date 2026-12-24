// Listing 47.12: private members without searching
using System.Runtime.CompilerServices;

var card = new Card("Ana");
Inside.Pin(card)++;                                            // a reference to the field itself
Console.WriteLine($"the secret number: {Inside.Pin(card)}, accepted: {card.Check(4712)}");
Console.WriteLine($"the private method: {Inside.Mask(card, 2)}");
Console.WriteLine($"the private constructor: {Inside.Create("Ion", 1234).Check(1234)}");
try
{
    Inside.Wrong(card);
}
catch (MissingFieldException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static class Inside
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "pin")]
    public static extern ref int Pin(Card card);

    [UnsafeAccessor(UnsafeAccessorKind.Method)]                // without a Name, the method has the same one
    public static extern string Mask(Card card, int visible);

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    public static extern Card Create(string owner, int pin);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "code")]  // there is no such field
    public static extern ref int Wrong(Card card);
}

class Card
{
    private int pin = 4711;

    public Card(string owner) => Owner = owner;
    private Card(string owner, int pin) : this(owner) => this.pin = pin;

    public string Owner { get; }
    public bool Check(int number) => number == pin;
    private string Mask(int visible) => pin.ToString()[..visible].PadRight(4, '*');
}
