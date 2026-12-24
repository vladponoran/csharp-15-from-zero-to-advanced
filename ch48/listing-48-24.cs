// Listing 48.24: #pragma warning works from line to line
int first = 1;                                          // CS0219

#pragma warning disable CS0219                          // the example needs unused variables
int second = 2;
int third = 3;
#pragma warning restore CS0219

int fourth = 4;                                         // CS0219 again

Show(
#pragma warning disable CS0618
    Prices.Old,
#pragma warning restore CS0618
    Prices.Old);                                        // CS0618, for this line only

#pragma warning disable                                 // everything, up to the end of the file or the next restore
int fifth = 5;
Show(Prices.Old, Prices.Old);
#pragma warning restore CS0219                          // only this one comes back
int sixth = 6;                                          // CS0219
Show(Prices.Old, Prices.Old);

#pragma warning disable CS0103
Console.WriteLine(seventh);                             // an error cannot be switched off

static void Show(decimal a, decimal b) => Console.WriteLine(a + b);

static class Prices
{
    [Obsolete("use the list of 2027")]
    public const decimal Old = 0.20m;
}
