// Exercise 9.5 (solution): the towers of Hanoi
int moves = 0;
Hanoi(3, 'A', 'C', 'B');
Console.WriteLine($"3 disks: {moves} moves");

foreach (int disks in (int[])[1, 5, 10, 20])
{
    moves = 0;
    Hanoi(disks, 'A', 'C', 'B', print: false);
    Console.WriteLine($"{disks} disks: {moves} moves, 2^{disks} - 1 = {(1 << disks) - 1}");
}

void Hanoi(int n, char from, char to, char via, bool print = true)
{
    if (n == 0)
    {
        return;
    }
    Hanoi(n - 1, from, via, to, print);
    moves++;
    if (print)
    {
        Console.WriteLine($"move disk {n} from {from} to {to}");
    }
    Hanoi(n - 1, via, to, from, print);
}
