// Listing 13.3: instance methods, this, overloading and method chaining
Counter clicks = new Counter();
Counter visits = new Counter();

clicks.Increment();
clicks.Increment();
visits.Add(10);
Console.WriteLine($"clicks: {clicks.GetValue()}, visits: {visits.GetValue()}");

clicks.SetStep(5);
clicks.Increment();
Console.WriteLine($"clicks after SetStep(5) and Increment(): {clicks.GetValue()}");

visits.Add(clicks);                                 // the overload that takes another Counter
Console.WriteLine($"visits after Add(clicks): {visits.GetValue()}");

int total = new Counter().Add(1).Add(2).Add(3).GetValue();   // each Add returns this
Console.WriteLine($"chained: {total}");

Console.WriteLine($"clicks.IsSameAs(clicks): {clicks.IsSameAs(clicks)}, clicks.IsSameAs(visits): {clicks.IsSameAs(visits)}");

class Counter
{
    private int value;
    private int step = 1;                           // a field initializer: runs for every new Counter

    public void Increment()
    {
        value += step;                              // value and step of the object the method was called on
    }

    public void SetStep(int step)
    {
        this.step = step;                           // this.step is the field, step the parameter
    }

    public Counter Add(int amount)
    {
        value += amount;
        return this;                                // the current object, so calls can be chained
    }

    public Counter Add(Counter other)               // overloads are allowed in classes
    {
        value += other.value;                       // private fields of another Counter are accessible here
        return this;
    }

    public int GetValue() => value;

    public bool IsSameAs(Counter other) => this == other;   // compares references
}
