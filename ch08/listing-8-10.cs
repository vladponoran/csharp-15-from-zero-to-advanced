// Listing 8.10: labeled jumps across three levels, and a label shared with goto
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
int tests = 0;
int foundA = 0, foundB = 0, foundC = 0;

triple:
for (int a = 1; a <= 20; a++)
{
    for (int b = a + 1; b <= 20; b++)
    {
        for (int c = b + 1; c <= 20; c++)
        {
            tests++;
            if (a * a + b * b == c * c)
            {
                foundA = a;
                foundB = b;
                foundC = c;
                break triple;               // leaves all three loops
            }
        }
    }
}
Console.WriteLine($"{foundA}² + {foundB}² = {foundC}², found after {tests} tests");

int attempt = 0;
retry:
for (int step = 1; step <= 3; step++)
{
    Console.Write($"[{attempt}:{step}] ");
    if (attempt == 0 && step == 2)
    {
        attempt++;
        Console.Write("restart ");
        goto retry;
    }
    if (step == 3)
    {
        break retry;
    }
}
Console.WriteLine($"<- goto retry restarted the loop; break retry ended it");
