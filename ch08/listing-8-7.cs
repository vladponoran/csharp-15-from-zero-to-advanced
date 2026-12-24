// Listing 8.7: for or foreach: reverse order, a position, and two arrays in parallel
string[] steps = ["wake up", "make coffee", "write code"];

for (int i = steps.Length - 1; i >= 0; i--)
{
    Console.Write($"{steps[i]}; ");
}
Console.WriteLine("<- reverse order with for");

int position = 0;
foreach (string step in steps)
{
    position++;
    Console.Write($"{position}. {step}  ");
}
Console.WriteLine("<- foreach with a counter of its own");

string[] names = ["Ana", "Bogdan", "Carmen"];
int[] scores = [87, 92, 78];
int best = 0;
for (int i = 1; i < names.Length; i++)
{
    if (scores[i] > scores[best])
    {
        best = i;
    }
}
Console.WriteLine($"best: {names[best]} with {scores[best]} (same index in both arrays)");

int[] shorter = [1, 2];
int pairs = Math.Min(names.Length, shorter.Length);
for (int i = 0; i < pairs; i++)
{
    Console.Write($"{names[i]}={shorter[i]} ");
}
Console.WriteLine($"<- only {pairs} pairs: the shorter array decides");
