// Listing 25.6: constraints on several type parameters
var cards = new Catalog<int, Card>();
Card ada = cards.GetOrCreate(7);
ada.Holder = "Ada";
Card again = cards.GetOrCreate(7);                     // the same key: the same object
cards.GetOrCreate(9).Holder = "Grace";

Console.WriteLine($"{cards.Count} cards, same object for key 7: {ReferenceEquals(ada, again)}, holder {again.Holder}");
Console.WriteLine($"card 9: {cards.GetOrCreate(9).Holder}, card 12: {cards.GetOrCreate(12).Holder}");
Console.WriteLine($"now {cards.Count} cards");

class Catalog<TKey, TItem>
    where TKey : notnull                               // one where clause for each type parameter
    where TItem : class, new()                         // several constraints, separated by commas
{
    private TKey[] keys = new TKey[4];
    private TItem[] items = new TItem[4];
    private int count;

    public int Count => count;

    public TItem GetOrCreate(TKey key)
    {
        for (int i = 0; i < count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(keys[i], key))
            {
                return items[i];
            }
        }
        if (count == keys.Length)
        {
            Array.Resize(ref keys, count * 2);
            Array.Resize(ref items, count * 2);
        }
        keys[count] = key;
        items[count] = new TItem();                    // allowed by new()
        return items[count++];
    }
}

class Card
{
    public string Holder { get; set; } = "(nobody)";
}
