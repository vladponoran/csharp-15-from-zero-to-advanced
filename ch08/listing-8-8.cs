// Listing 8.8: break and continue
int[] readings = [12, -1, 15, 0, 18, 999, 21];

int sum = 0, used = 0;
foreach (int r in readings)
{
    if (r == 999)
    {
        Console.WriteLine("end marker 999: break");
        break;
    }
    if (r <= 0)
    {
        Console.WriteLine($"skipping {r}: continue");
        continue;
    }
    sum += r;
    used++;
}
Console.WriteLine($"used {used} readings, sum {sum}");

int firstNegative = -1;
for (int i = 0; i < readings.Length; i++)
{
    if (readings[i] < 0)
    {
        firstNegative = i;
        break;
    }
}
Console.WriteLine($"first negative at index {firstNegative}");

for (int i = 1; i <= 10; i++)
{
    if (i % 3 != 0)
    {
        continue;   // in a for loop, continue still runs i++
    }
    Console.Write($"{i} ");
}
Console.WriteLine("<- multiples of 3");

foreach (string cmd in (string[])["go", "stop", "go"])
{
    switch (cmd)
    {
        case "stop":
            Console.WriteLine("stop: this break leaves only the switch");
            break;
        default:
            Console.WriteLine(cmd);
            break;
    }
}

int x = 0;
while (x < 10)
{
    x++;
    if (x % 2 == 0)
    {
        continue;   // in a while loop, continue jumps to the condition
    }
    if (x > 6)
    {
        break;
    }
    Console.Write($"{x} ");
}
Console.WriteLine($"<- odd numbers up to 6, x = {x}");
