// Listing 7.10: blocks and variable scope
int total = 0;
{
    int bonus = 5;
    total += bonus;
}
// bonus no longer exists here; total does.
Console.WriteLine($"total = {total}");

for (int round = 1; round <= 2; round++)
{
    int doubled = round * 2;
    Console.WriteLine($"round {round}: doubled = {doubled}");
}

if (total > 0)
{
    string message = "positive";
    Console.WriteLine(message);
}
else
{
    string message = "not positive";
    Console.WriteLine(message);
}

int option = 2;
switch (option)
{
    case 1:
        string text = "one";
        Console.WriteLine(text);
        break;
    case 2:
        text = "two: the variable of case 1 is in scope, but was never assigned here";
        Console.WriteLine(text);
        break;
}

switch (option)
{
    case 1:
    {
        string label = "one";
        Console.WriteLine(label);
        break;
    }
    case 2:
    {
        string label = "two, with braces each section has its own scope";
        Console.WriteLine(label);
        break;
    }
}
