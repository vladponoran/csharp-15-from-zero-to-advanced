// Listing 19.8: method calls that change a copy without any error
Turnstile gate = new Turnstile();
gate.Count.Increment();                       // Count is a property: the call changes a copy
gate.Count.Increment();
Console.WriteLine($"through the property: {gate.Count.Value}");

gate.Total.Increment();                       // Total is a field: the call changes it
gate.Total.Increment();
Console.WriteLine($"through the field:    {gate.Total.Value}");

Tally[] tallies = new Tally[2];
tallies[0].Increment();                       // an array element is a variable
Tally copy = tallies[1];
copy.Increment();                             // the copy changes, the element does not
Console.WriteLine($"array: {tallies[0].Value} {tallies[1].Value}, copy: {copy.Value}");

foreach (Tally t in tallies)
{
    t.Increment();                            // allowed, but changes the iteration variable
    Console.WriteLine($"  iteration variable: {t.Value}");
}
Console.WriteLine($"after foreach: {tallies[0].Value} {tallies[1].Value}");

for (int i = 0; i < tallies.Length; i++)
{
    tallies[i].Increment();                   // changes the elements themselves
}
Console.WriteLine($"after for:     {tallies[0].Value} {tallies[1].Value}");

MakeTally().Increment();                      // changes a temporary that is then discarded

static Tally MakeTally() => new Tally();

struct Tally
{
    public int Value;

    public void Increment() => Value++;
}

class Turnstile
{
    public Tally Count { get; set; }
    public Tally Total;
}
