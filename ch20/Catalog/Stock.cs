// Stock.cs: how many copies a title has, and how many are lent
readonly record struct Stock(int Total, int OnLoan)
{
    public int Available => Total - OnLoan;

    public Stock Lend()
    {
        if (Available == 0)
        {
            throw new InvalidOperationException("No copy is available.");
        }
        return this with { OnLoan = OnLoan + 1 };
    }

    public Stock Return()
    {
        if (OnLoan == 0)
        {
            throw new InvalidOperationException("No copy is on loan.");
        }
        return this with { OnLoan = OnLoan - 1 };
    }
}
