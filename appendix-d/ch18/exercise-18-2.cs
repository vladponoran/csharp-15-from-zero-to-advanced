// Exercise 18.2: predict the output
IGreeter a = new Base();
IGreeter b = new Derived();
IGreeter c = new Again();
Derived d = new Derived();

Console.WriteLine(a.Hello());
Console.WriteLine(b.Hello());
Console.WriteLine(c.Hello());
Console.WriteLine(d.Hello());
Console.WriteLine(b.Bye());
Console.WriteLine(c.Bye());
Console.WriteLine(((IFarewell)d).Bye());

interface IGreeter
{
    string Hello();
    string Bye() => "IGreeter.Bye";
}

interface IFarewell
{
    string Bye();
}

class Base : IGreeter
{
    public string Hello() => "Base.Hello";
}

class Derived : Base, IFarewell
{
    public new string Hello() => "Derived.Hello";
    public string Bye() => "Derived.Bye";
}

class Again : Derived, IGreeter { }
