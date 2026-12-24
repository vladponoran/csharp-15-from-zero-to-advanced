// Listing 9.3: parameters receive copies of the arguments
int count = 10;
Increment(count);
Console.WriteLine($"after Increment(count): count = {count}");

string name = "ana";
Capitalize(name);
Console.WriteLine($"after Capitalize(name): name = {name}");

int[] scores = [70, 80, 90];
AddBonus(scores);
Console.WriteLine($"after AddBonus(scores): {scores[0]}, {scores[1]}, {scores[2]}");

ReplaceArray(scores);
Console.WriteLine($"after ReplaceArray(scores): {scores[0]}, {scores[1]}, {scores[2]}, Length = {scores.Length}");

static void Increment(int value)
{
    value++;                                  // changes the copy only
    Console.WriteLine($"  inside Increment: value = {value}");
}

static void Capitalize(string text)
{
    text = char.ToUpper(text[0]) + text.Substring(1);   // a new string, stored in the copy
    Console.WriteLine($"  inside Capitalize: text = {text}");
}

static void AddBonus(int[] values)
{
    for (int i = 0; i < values.Length; i++)
    {
        values[i] += 5;                       // the copy refers to the same array
    }
}

static void ReplaceArray(int[] values)
{
    values = [1, 2];                          // the copy now refers to a new array
    Console.WriteLine($"  inside ReplaceArray: Length = {values.Length}");
}
