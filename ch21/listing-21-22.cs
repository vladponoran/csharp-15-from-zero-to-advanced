// Listing 21.22: user-defined compound assignment and instance increment operators (C# 14)
Tally tally = new Tally(10);
Tally alias = tally;
tally += 5;                          // instance operator +=: changes the object
Console.WriteLine($"tally = {tally.Value}, alias = {alias.Value}, same object: {ReferenceEquals(tally, alias)}");
++tally;                             // instance operator ++
tally++;                             // result not used: instance operator ++ again
Console.WriteLine($"after ++tally and tally++: {tally.Value}");
Tally copy = tally++;                // result used: the static operator ++
Console.WriteLine($"copy = {copy.Value}, tally = {tally.Value}, same object: {ReferenceEquals(copy, tally)}");
Tally sum = tally + 1;               // the binary operator is still separate
Console.WriteLine($"tally + 1 = {sum.Value}, tally unchanged: {tally.Value}");

Shelf shelf = new Shelf();
shelf.Count += 2;                    // a property is not a variable: static + and the setter
Console.WriteLine($"through a property: {shelf.Count.Value}");
Tally[] tallies = [new Tally(0)];
tallies[0] += 3;                     // an array element is a variable
Console.WriteLine($"array element: {tallies[0].Value}");

Steps steps = new Steps(1);
Steps stepsCopy = steps;
steps += 4;                          // on a struct: changes the variable in place
Console.WriteLine($"struct: steps = {steps.Value}, copy = {stepsCopy.Value}");

class Tally(int value)
{
    public int Value { get; private set; } = value;

    public void operator +=(int amount)
    {
        Console.WriteLine($"  instance += {amount}");
        Value += amount;
    }

    public void operator ++()
    {
        Console.WriteLine("  instance ++");
        Value++;
    }

    public static Tally operator ++(Tally t)
    {
        Console.WriteLine("  static ++");
        return new Tally(t.Value + 1);
    }

    public static Tally operator +(Tally t, int amount)
    {
        Console.WriteLine("  static +");
        return new Tally(t.Value + amount);
    }
}

class Shelf
{
    public Tally Count { get; set; } = new Tally(0);
}

struct Steps(int value)
{
    public int Value { get; private set; } = value;
    public void operator +=(int amount) => Value += amount;
}
