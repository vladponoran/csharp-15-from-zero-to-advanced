// Listing 47.11: private members are not a secret
using System.Reflection;

const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance;
var card = new GoldCard("Ana");

FieldInfo pin = typeof(Card).GetField("pin", Hidden)!;
Console.WriteLine($"the secret number: {pin.GetValue(card)}");
pin.SetValue(card, 1111);
Console.WriteLine($"accepted: {card.Check(1111)}");

FieldInfo owner = typeof(Card).GetField("owner", Hidden)!;     // readonly
owner.SetValue(card, "Ion");
Console.WriteLine($"the owner: {card.Owner}");

Console.WriteLine($"asked of the derived class: {typeof(GoldCard).GetField("pin", Hidden)?.Name ?? "not found"}");
Console.WriteLine($"the automatic property:     {typeof(Card).GetField("<Limit>k__BackingField", Hidden)?.Name ?? "not found"}");

FieldInfo library = typeof(Card).GetField("library", BindingFlags.NonPublic | BindingFlags.Static)!;
Console.WriteLine($"a static field needs no object: {library.GetValue(null)}");
try
{
    library.SetValue(null, "another one");                     // static readonly
}
catch (FieldAccessException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

class Card(string name)
{
    private static readonly string library = "City library";
    private readonly string owner = name;
    private int pin = 4711;

    public string Owner => $"{owner}, {library}";
    public int Limit { get; } = 5;
    public bool Check(int number) => number == pin;
}

class GoldCard(string name) : Card(name);
