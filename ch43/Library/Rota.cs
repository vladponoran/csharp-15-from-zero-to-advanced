namespace Library;

public static class Rota
{
    // An endless schedule: one meeting every interval days, hosted by the members in turn,
    // skipping the dates for which isOpen says no.
    public static IEnumerable<(DateOnly Date, Member Host)> Meetings(
        IReadOnlyList<Member> members, DateOnly first, int interval, Func<DateOnly, bool>? isOpen = null)
    {
        ArgumentOutOfRangeException.ThrowIfZero(members.Count);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(interval);
        return Endless(members, first, interval, isOpen ?? (static _ => true));

        static IEnumerable<(DateOnly, Member)> Endless(
            IReadOnlyList<Member> members, DateOnly date, int interval, Func<DateOnly, bool> isOpen)
        {
            for (int turn = 0; ; date = date.AddDays(interval))
            {
                if (isOpen(date))
                {
                    yield return (date, members[turn++ % members.Count]);
                }
            }
        }
    }
}
