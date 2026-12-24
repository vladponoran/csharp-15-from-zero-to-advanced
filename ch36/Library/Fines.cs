namespace Library;

// Fine policies are pure functions from days late to an amount, built from small pieces.
public static class Fines
{
    public static Func<int, Money> PerDay(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        return days => new Money(Math.Max(days, 0) * amount);
    }

    public static Func<int, Money> Flat(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        return days => new Money(days > 0 ? amount : 0m);
    }

    extension(Func<int, Money> policy)
    {
        // The first graceDays days are free: the policy sees the days after them.
        public Func<int, Money> AfterGrace(int graceDays) => days => policy(Math.Max(days - graceDays, 0));

        public Func<int, Money> CappedAt(decimal maximum) =>
            days =>
            {
                Money fine = policy(days);
                return fine.Amount > maximum ? new Money(maximum) : fine;
            };

        public Func<int, Money> Plus(Func<int, Money> other) => days => policy(days) + other(days);
    }
}
