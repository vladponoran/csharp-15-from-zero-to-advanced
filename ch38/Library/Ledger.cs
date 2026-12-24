namespace Library;

// Keeps the fines that members owe, by listening to a desk; refuses loans to members who owe too much.
public sealed class FineLedger(decimal limit)
{
    private readonly Dictionary<int, Money> owed = [];
    private readonly List<(Member Member, Money Fine)> fines = [];                // every fine, in order

    public IReadOnlyList<(Member Member, Money Fine)> Fines => fines;

    public Money Owes(Member member) => owed.GetValueOrDefault(member.Id);

    public void Pay(Member member) => owed.Remove(member.Id);

    // What everybody owes, as a sequence of pairs that cannot be cast back to the dictionary.
    public IEnumerable<(int MemberId, Money Owed)> Debts() => owed.Select(p => (p.Key, p.Value));

    public Money Total => owed.Values.Total();                                    // our own operator

    // Subscribes to both events and returns the action that undoes both subscriptions.
    public Action Attach(LendingDesk desk)
    {
        desk.Activity += OnActivity;
        desk.Lending += OnLending;
        return () =>
        {
            desk.Activity -= OnActivity;
            desk.Lending -= OnLending;
        };
    }

    private void OnActivity(object? sender, DeskEventArgs e)
    {
        if (e.Kind == DeskEventKind.Fine)
        {
            owed[e.Member.Id] = Owes(e.Member) + e.Fine;
            fines.Add((e.Member, e.Fine));
        }
    }

    private void OnLending(object? sender, LendingEventArgs e)
    {
        Money debt = Owes(e.Member);
        if (debt.Amount > limit)
        {
            e.Cancel = true;
            e.Reason = $"owes {debt}, more than the limit of {limit:0.00}";
        }
    }
}
