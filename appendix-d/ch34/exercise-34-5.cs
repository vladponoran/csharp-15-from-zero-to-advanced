// Exercise 34.5: payments as a union, and fees decided by patterns that look inside it
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var today = new DateOnly(2027, 1, 4);
(Payment Payment, decimal Amount)[] payments =
[
    (new Card("4111", "Visa", new DateOnly(2028, 5, 31)), 120m),
    (new Card("3782", "Amex", new DateOnly(2027, 12, 31)), 120m),
    (new Card("5500", "Mastercard", new DateOnly(2026, 11, 30)), 40m),
    (new Cash(50m), 42.30m),
    (new Cash(20m), 42.30m),
    (new Voucher("XMAS", 25m, new DateOnly(2027, 1, 6)), 18m),
    (new Voucher("SPRING", 25m, new DateOnly(2026, 4, 30)), 18m),
    (new Voucher("BIG", 100m, new DateOnly(2027, 3, 1)), 130m),
    (default, 10m),
];
foreach (var (payment, amount) in payments)
{
    Console.WriteLine($"{Describe(payment),-26} {amount,7:0.00}: {Settle(payment, amount, today)}");
}

// (a) Type patterns see the contents of the union; property patterns with names need the type first
static string Describe(Payment payment) => payment switch
{
    Card { Network: var network, Number: var number } => $"{network} card {number}",
    Cash { Given: var given } => $"cash, {given:0.00} given",
    Voucher { Code: var code } => $"voucher {code}",
    null => "no payment",
};

// (b) A tuple of the union and the amount: one arm per rule of the cash desk
static string Settle(Payment payment, decimal amount, DateOnly today) => (payment, amount) switch
{
    (null, _) => "refused: no means of payment",
    (Card { Expires: var expires }, _) when expires < today => $"refused: card expired on {expires:yyyy-MM-dd}",
    (Card { Network: "Amex" }, var a) => $"paid, fee {a * 0.03m:0.00}",
    (Card, > 100m) => $"paid, fee {amount * 0.015m:0.00}",
    (Card, _) => "paid, no fee",
    (Cash { Given: var given }, var a) when given < a => $"refused: {a - given:0.00} missing",
    (Cash { Given: var given }, var a) => $"paid, change {given - a:0.00}",
    (Voucher { Expires: var expires }, _) when expires < today => "refused: voucher expired",
    (Voucher { Value: var value }, var a) when value >= a => $"paid, {value - a:0.00} left on the voucher",
    (Voucher { Value: var value }, var a) => $"partly paid: {a - value:0.00} still to pay",
};

record Card(string Number, string Network, DateOnly Expires);
record Cash(decimal Given);
record Voucher(string Code, decimal Value, DateOnly Expires);
union Payment(Card, Cash, Voucher);
