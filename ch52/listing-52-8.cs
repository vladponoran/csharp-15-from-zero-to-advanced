// Listing 52.8: five features in a few lines
HashSet<string> names = [with(StringComparer.OrdinalIgnoreCase), "Alba", "ALBA"];   // 1. with(...)
rows:
for (int row = 0; row < 3; row++)
{
    for (int seat = 0; seat < 3; seat++)
    {
        if (seat == row)
        {
            continue rows;                                                          // 2. labeled continue
        }
        names.Add($"{row}/{seat}");
    }
}
bool third = 5[2];                                                                  // 3. extension indexer
Lamp lamp = new Off();
string text = lamp switch { On => "on", Off => "off" };
Answer answer = 42;
string kind = answer switch { int => "a number", string => "a text" };
Console.WriteLine($"{names.Count} names, bit 2 is {third}, the lamp is {text}, the answer is {kind}");

static class Bits
{
    extension(int number)
    {
        public bool this[int bit] => (number & 1 << bit) != 0;
    }
}
closed record Lamp;                                                                 // 4. closed
sealed record On : Lamp;
sealed record Off : Lamp;
union Answer(int, string);                                                          // 5. union
