namespace Library;

public static class Functions
{
    public static Func<T, bool> Not<T>(Func<T, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return x => !condition(x);
    }

    extension<T>(Func<T, bool> first)
    {
        public Func<T, bool> And(Func<T, bool> second) => x => first(x) && second(x);
        public Func<T, bool> Or(Func<T, bool> second) => x => first(x) || second(x);
    }

    extension<T, TResult>(Func<T, TResult> first)
    {
        public Func<T, TNext> Then<TNext>(Func<TResult, TNext> second) => x => second(first(x));
    }
}
