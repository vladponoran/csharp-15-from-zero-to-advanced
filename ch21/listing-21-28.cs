// Listing 21.28: an indexer by position and an indexer by title
Shelf shelf = new Shelf(4);
shelf[0] = "Dune";                     // set accessor
shelf[2] = "Emma";
Console.WriteLine($"shelf[0] = {shelf[0]}, shelf[1] = {shelf[1] ?? "(empty)"}");
Console.WriteLine($"position of Emma: {shelf["Emma"]}, of Ulysses: {shelf["Ulysses"]}");
shelf[1] ??= "Beloved";                // get, then set because it was null
shelf[0] += " Messiah";                // get, then set
for (int i = 0; i < shelf.Capacity; i++)
    Console.WriteLine($"  {i}: {shelf[i] ?? "-"}");

try
{
    shelf[4] = "Hamlet";
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine(e.Message);
}

class Shelf(int capacity)
{
    private readonly string?[] slots = new string?[capacity];

    public int Capacity => slots.Length;

    public string? this[int position]
    {
        get
        {
            Check(position);
            return slots[position];
        }
        set
        {
            Check(position);
            Console.WriteLine($"  set [{position}] = {value}");
            slots[position] = value;
        }
    }

    public int this[string title] => Array.IndexOf(slots, title);   // get only

    private void Check(int position)
    {
        if (position < 0 || position >= slots.Length)
            throw new ArgumentOutOfRangeException(nameof(position), position, $"The shelf has {slots.Length} slots.");
    }
}
