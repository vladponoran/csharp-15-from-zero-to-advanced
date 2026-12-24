// Exercise 30.4: from an impure calculation to a pure one
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// The pure version: everything it needs comes in, everything it produces goes out
var rules = new PointsRules(PointsPerEuro: 1, WeekendBonus: 2, ExpiryDays: 365);
var account = new PointsAccount("Ana", 120, new DateOnly(2026, 3, 1));
Purchase saturday = new(48.90m, new DateOnly(2027, 1, 9));
Purchase monday = new(20m, new DateOnly(2027, 1, 11));

PointsAccount afterSaturday = Points.Apply(account, saturday, rules);
PointsAccount afterMonday = Points.Apply(afterSaturday, monday, rules);
Console.WriteLine($"start:          {account}");
Console.WriteLine($"after Saturday: {afterSaturday}");
Console.WriteLine($"after Monday:   {afterMonday}");
Console.WriteLine($"the same call again gives an equal result: {Points.Apply(account, saturday, rules) == afterSaturday}");
Console.WriteLine($"the original is unchanged: {account}");

var expired = new PointsAccount("Ion", 300, new DateOnly(2025, 12, 1));
Console.WriteLine($"expired:        {Points.Apply(expired, monday, rules)}");

public sealed record PointsRules(int PointsPerEuro, int WeekendBonus, int ExpiryDays);
public sealed record Purchase(decimal Amount, DateOnly Date);
public sealed record PointsAccount(string Name, int Points, DateOnly LastActivity)
{
    public override string ToString() => $"{Name}: {Points} points, last activity {LastActivity:yyyy-MM-dd}";
}

public static class Points
{
    // Before: read DateTime.Now, a static bonus field, and changed account.Points in place.
    public static int Earned(Purchase purchase, PointsRules rules)
    {
        int points = (int)Math.Floor(purchase.Amount) * rules.PointsPerEuro;
        bool weekend = purchase.Date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        return weekend ? points * rules.WeekendBonus : points;
    }

    public static PointsAccount Apply(PointsAccount account, Purchase purchase, PointsRules rules)
    {
        bool expired = purchase.Date.DayNumber - account.LastActivity.DayNumber > rules.ExpiryDays;
        int kept = expired ? 0 : account.Points;
        return account with { Points = kept + Earned(purchase, rules), LastActivity = purchase.Date };
    }
}
