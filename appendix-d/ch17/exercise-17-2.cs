// Exercise 17.2: Predict the output
Base x = new Derived();
Derived y = (Derived)x;
Console.WriteLine(x.Name());
Console.WriteLine(y.Name());
Console.WriteLine(x.Show());
Console.WriteLine(y.Show());
Console.WriteLine(x.Size(1));
Console.WriteLine(y.Size(1));

class Base
{
    public Base() => Console.WriteLine($"Base(): {Name()}");
    public virtual string Name() => "Base";
    public string Show() => $"Base.Show -> {Name()}";
    public virtual string Size(int n) => $"Base.Size(int {n})";
}

class Derived : Base
{
    private string suffix = "!";
    public Derived() => suffix = "?";
    public override string Name() => "Derived" + suffix;
    public new string Show() => $"Derived.Show -> {base.Show()}";
    public override string Size(int n) => $"Derived.Size(int {n})";
    public string Size(long n) => $"Derived.Size(long {n})";
}
