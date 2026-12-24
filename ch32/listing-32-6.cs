// Listing 32.6: Sum and Average exist only for five numeric types (build only)
Money[] fines = [new(0.50m), new(2.25m)];

var total = fines.Sum();                           // CS1929: no Sum for IEnumerable<Money>
var average = fines.Average();                     // CS1929: no Average either
decimal amount = fines.Sum(f => f.Amount);         // a selector to decimal: compiles
var largest = fines.Max();                         // the generic Max<TSource>: compiles

readonly record struct Money(decimal Amount)
{
    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
}
