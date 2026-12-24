// Listing 16.32: an object cannot change its class, but it can change its parts
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// With inheritance: the kind of membership is the class of the object
BasicMember ana = new BasicMember("Ana");
Loan loan = new Loan("Dune", ana);
PremiumMember upgraded = new PremiumMember(ana.Name);   // a new object; loan still refers to the old one
Console.WriteLine($"inheritance: loan.Borrower is {loan.Borrower.GetType().Name}, limit {loan.Borrower.MaxLoans}");
Console.WriteLine($"             upgraded is {upgraded.GetType().Name}, limit {upgraded.MaxLoans}, same object: {object.ReferenceEquals(loan.Borrower, upgraded)}");

// With composition: the kind of membership is a part of the object
Member bogdan = new Member("Bogdan", Plan.Basic);
Booking booking = new Booking("Emma", bogdan);
bogdan.ChangePlan(Plan.Premium);                    // the same object, with another part
Console.WriteLine($"composition: booking.Borrower plan {booking.Borrower.CurrentPlan.Name}, limit {booking.Borrower.CurrentPlan.MaxLoans}, fee {booking.Borrower.CurrentPlan.DailyFee:F2}");

class BasicMember
{
    public BasicMember(string name) => Name = name;

    public string Name { get; }
    public int MaxLoans { get; protected init; } = 3;
}

class PremiumMember : BasicMember
{
    public PremiumMember(string name) : base(name) => MaxLoans = 10;
}

class Loan
{
    public Loan(string title, BasicMember borrower)
    {
        Title = title;
        Borrower = borrower;
    }

    public string Title { get; }
    public BasicMember Borrower { get; }
}

class Plan
{
    public static readonly Plan Basic = new Plan("Basic", 3, 0.50m);
    public static readonly Plan Premium = new Plan("Premium", 10, 0.10m);

    private Plan(string name, int maxLoans, decimal dailyFee)
    {
        Name = name;
        MaxLoans = maxLoans;
        DailyFee = dailyFee;
    }

    public string Name { get; }
    public int MaxLoans { get; }
    public decimal DailyFee { get; }
}

class Member
{
    public Member(string name, Plan plan)
    {
        Name = name;
        CurrentPlan = plan;
    }

    public string Name { get; }
    public Plan CurrentPlan { get; private set; }   // a part that can be replaced

    public void ChangePlan(Plan plan) => CurrentPlan = plan;
}

class Booking
{
    public Booking(string title, Member borrower)
    {
        Title = title;
        Borrower = borrower;
    }

    public string Title { get; }
    public Member Borrower { get; }
}
