// Listing 21.17: arithmetic operators for a Money struct
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Money fine = new Money(2.50m);
Money fee = new Money(0.75m);

Console.WriteLine($"fine + fee      = {fine + fee}");
Console.WriteLine($"fine - fee      = {fine - fee}");
Console.WriteLine($"-fine           = {-fine}");
Console.WriteLine($"fine * 3        = {fine * 3}");
Console.WriteLine($"3 * fine        = {3 * fine}");
Console.WriteLine($"fine / 4        = {fine / 4}");
Console.WriteLine($"fine / fee      = {fine / fee:0.####}");
Console.WriteLine($"fee + fine * 2  = {fee + fine * 2}   (* before +, as usual)");

Money total = Money.Zero;
total += fine;                     // total = total + fine
total -= fee;                      // total = total - fee
total *= 2;                        // total = total * 2
Console.WriteLine($"after +=, -=, *= : {total}");

Money same = Money.Add(fine, fee); // the method behind the operator, for other languages
Console.WriteLine($"Money.Add(fine, fee) = {same}");

readonly struct Money(decimal amount)
{
    public static readonly Money Zero = new Money(0m);

    public decimal Amount { get; } = Math.Round(amount, 2);

    public static Money operator +(Money left, Money right) => new Money(left.Amount + right.Amount);
    public static Money operator -(Money left, Money right) => new Money(left.Amount - right.Amount);
    public static Money operator -(Money value) => new Money(-value.Amount);
    public static Money operator *(Money left, decimal factor) => new Money(left.Amount * factor);
    public static Money operator *(decimal factor, Money right) => right * factor;
    public static Money operator /(Money left, decimal divisor) => new Money(left.Amount / divisor);
    public static decimal operator /(Money left, Money right) => left.Amount / right.Amount;

    public static Money Add(Money left, Money right) => left + right;

    public override string ToString() => $"{Amount:0.00} EUR";
}
