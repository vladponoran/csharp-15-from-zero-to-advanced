// Listing 16.30: a private constructor and nested derived classes: a hierarchy nobody else can extend
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Membership[] plans = [Membership.Student, Membership.Adult, Membership.Senior];
foreach (Membership plan in plans)
{
    Console.WriteLine($"{plan.Name,-8} {plan.GetType().Name,-14} yearly fee {plan.YearlyFee,6:F2}, discounted: {plan is Membership.Discounted}");
}

class Membership
{
    public static readonly Membership Adult = new Standard("Adult", 40m);
    public static readonly Membership Student = new Discounted("Student", 40m, 50);
    public static readonly Membership Senior = new Discounted("Senior", 40m, 25);

    private Membership(string name, decimal yearlyFee)  // private: only code inside Membership may call it
    {
        Name = name;
        YearlyFee = yearlyFee;
    }

    public string Name { get; }
    public decimal YearlyFee { get; }

    public sealed class Standard : Membership       // nested: sees the private constructor
    {
        public Standard(string name, decimal fee) : base(name, fee) { }
    }

    public sealed class Discounted : Membership
    {
        public Discounted(string name, decimal fee, int percent) : base(name, fee * (100 - percent) / 100)
        {
            Percent = percent;
        }

        public int Percent { get; }
    }
}

// class Family : Membership                       // outside Membership:
// {
//     public Family() : base("Family", 90m) { }   // CS0122: the constructor is private
// }
