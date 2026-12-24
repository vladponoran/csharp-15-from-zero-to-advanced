// Listing 22.7: how much memory a union uses
using System.Runtime.CompilerServices;

Console.WriteLine($"size of a Pet: {Unsafe.SizeOf<Pet>()} bytes");
Dog rex = new Dog("Rex", "Labrador");
Pet pet = rex;
Console.WriteLine($"the union holds the same object: {ReferenceEquals(pet.Value, rex)}");

long bytes = 0;
for (int round = 0; round < 3; round++)          // the last round has no start-up costs
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    Pet[] pets = new Pet[1000];
    bytes = GC.GetAllocatedBytesForCurrentThread() - before;
}
Console.WriteLine($"an array of 1000 Pet values: {bytes} bytes");

for (int round = 0; round < 3; round++)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    pet = rex;                                       // a reference case: nothing to allocate
    bytes = GC.GetAllocatedBytesForCurrentThread() - before;
}
Console.WriteLine($"Pet from a Dog: {bytes} bytes");

IntOrString value = 0;
for (int round = 0; round < 3; round++)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    value = round;                                   // a value-type case: the int is boxed
    bytes = GC.GetAllocatedBytesForCurrentThread() - before;
}
Console.WriteLine($"IntOrString from an int: {bytes} bytes");
Console.WriteLine($"value.Value is a boxed {value.Value?.GetType().Name}: {value.Value}");

union Pet(Cat, Dog, Bird);
union IntOrString(int, string);

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Bird(string Name);
