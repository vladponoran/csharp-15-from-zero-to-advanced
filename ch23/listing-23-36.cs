// Listing 23.36: compound assignment and increment as instance extension operators
Tally tally = new Tally();
tally += 5;                                      // calls the extension operator +=
tally += 2;
Console.WriteLine($"tally: {tally.Total}, operations: {tally.Operations}");

Point point = new Point();
point += 3;                                      // ref receiver: the variable changes
point++;
++point;
Console.WriteLine($"point.X: {point.X}");

class Tally
{
    public int Total;
    public int Operations;
}

struct Point
{
    public int X;
}

static class CompoundOperators
{
    // A class: the receiver is a reference to the same object
    extension(Tally tally)
    {
        public void operator +=(int amount)
        {
            tally.Total += amount;
            tally.Operations++;
        }
    }

    // A struct: instance operators need a ref receiver
    extension(ref Point point)
    {
        public void operator +=(int amount) => point.X += amount;
        public void operator ++() => point.X++;
    }
}
