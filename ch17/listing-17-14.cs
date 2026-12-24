// Listing 17.14: new virtual starts a second chain of overrides
D d = new D();
A a = d;
B b = d;
C c = d;
Console.WriteLine($"a.M() = {a.M()}, b.M() = {b.M()}, c.M() = {c.M()}, d.M() = {d.M()}");

class A
{
    public virtual string M() => "A";
}

class B : A
{
    public override string M() => "B";             // overrides A.M
}

class C : B
{
    public new virtual string M() => "C";          // hides A.M and starts a new virtual method
}

class D : C
{
    public override string M() => "D";             // overrides C.M, not A.M
}
