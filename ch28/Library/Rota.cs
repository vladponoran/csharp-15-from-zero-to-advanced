namespace Library;

public static class Rota
{
    // An endless schedule: one meeting every interval days, hosted by the members in turn.
    public static IEnumerable<(DateOnly Date, Member Host)> Meetings(IReadOnlyList<Member> members, DateOnly first, int interval)
    {
        ArgumentOutOfRangeException.ThrowIfZero(members.Count);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(interval);
        return Endless(members, first, interval);

        static IEnumerable<(DateOnly, Member)> Endless(IReadOnlyList<Member> members, DateOnly date, int interval)
        {
            for (int turn = 0; ; turn++)
            {
                yield return (date, members[turn % members.Count]);
                date = date.AddDays(interval);
            }
        }
    }
}
