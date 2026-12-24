// Listing 19.6: copying a struct copies references, not the objects they refer to
Scores first = new Scores("Ana", [7, 8, 9]);
Scores second = first;                       // copies Name (a reference) and Marks (a reference)

second.Name = "Dan";                         // the copy now refers to another string
second.Marks[0] = 10;                        // the array is shared: both see the change
Console.WriteLine($"first:  {first.Name}, {string.Join(" ", first.Marks)}");
Console.WriteLine($"second: {second.Name}, {string.Join(" ", second.Marks)}");

Scores third = first.Clone();                // an explicit deep copy
third.Marks[1] = 1;
Console.WriteLine($"first:  {first.Name}, {string.Join(" ", first.Marks)}");
Console.WriteLine($"third:  {third.Name}, {string.Join(" ", third.Marks)}");

struct Scores(string name, int[] marks)
{
    public string Name = name;
    public int[] Marks = marks;

    public Scores Clone() => new Scores(Name, [.. Marks]);
}
