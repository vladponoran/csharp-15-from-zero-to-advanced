// Fine.cs: one late return, as an immutable record
sealed record Fine(string Reader, CallNumber Item, int DaysLate)
{
    public static readonly Money DailyRate = (Money)0.25m;
    public static readonly Money Cap = (Money)5m;

    public Money Amount => Money.Min(DailyRate * DaysLate, Cap);

    public override string ToString() => $"{Reader,-6} {Item,-10} {DaysLate,3} d late  {Amount,10}";
}
