// Listing 39.2: the unlucky order of steps, arranged on purpose
int copies = 100;
using var bothHaveRead = new Barrier(2);                       // lets nobody pass until two have arrived

var purchase = new Thread(() => Change("purchase", +50));
var loss = new Thread(() => Change("loss    ", -20));
purchase.Start();
loss.Start();
purchase.Join();
loss.Join();
Console.WriteLine($"100 + 50 - 20 = {copies}?");

void Change(string name, int amount)
{
    int read = copies;                                         // step 1: read
    bothHaveRead.SignalAndWait();
    int sum = read + amount;                                   // step 2: add
    Console.WriteLine($"{name}: has read {read}, writes {sum}");
    copies = sum;                                              // step 3: write
}
