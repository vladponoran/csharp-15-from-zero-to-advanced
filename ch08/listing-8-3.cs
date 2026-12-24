// Listing 8.3: the do-while loop
string[] inputs = ["abc", "-4", "120", "37"];
int index = 0;
int age;
do
{
    string text = inputs[index++];
    Console.Write($"input \"{text}\": ");
    if (!int.TryParse(text, out age))
    {
        Console.WriteLine("not a number");
        age = -1;
    }
    else if (age is < 0 or > 110)
    {
        Console.WriteLine("out of range");
    }
    else
    {
        Console.WriteLine("accepted");
    }
} while (age is < 0 or > 110);
Console.WriteLine($"age = {age}, after reading {index} inputs");

int count = 10;
do
{
    Console.WriteLine($"do-while runs at least once, even though count = {count}");
} while (count < 5);
