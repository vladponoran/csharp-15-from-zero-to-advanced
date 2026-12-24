// Listing 28.19: lazy evaluation, step by step
Console.WriteLine("1. calling Produce");
IEnumerable<int> numbers = Produce(3);
Console.WriteLine("2. Produce returned; nothing has been produced yet");

Console.WriteLine("3. the foreach begins");
foreach (int n in numbers)
{
    Console.WriteLine($"      consumer: received {n}");
}
Console.WriteLine("4. the foreach ended");

Console.WriteLine("5. a foreach that stops after the first element");
foreach (int n in numbers)
{
    Console.WriteLine($"      consumer: received {n}, that is enough");
    break;
}
Console.WriteLine("6. done");

static IEnumerable<int> Produce(int count)
{
    Console.WriteLine("   producer: started");
    for (int i = 1; i <= count; i++)
    {
        Console.WriteLine($"   producer: producing {i}");
        yield return i;
        Console.WriteLine($"   producer: resumed after {i}");
    }
    Console.WriteLine("   producer: finished");
}
