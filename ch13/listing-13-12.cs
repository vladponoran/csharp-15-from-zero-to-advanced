// Listing 13.12: references: two variables, one object
Box first = new Box(10);
Box second = first;                                 // copies the reference, not the object
second.Value = 99;
Console.WriteLine($"first.Value = {first.Value}, second.Value = {second.Value}");
Console.WriteLine($"same object: {first == second}, object.ReferenceEquals: {object.ReferenceEquals(first, second)}");

Box copy = first.Copy();                            // a new object with the same content
copy.Value = 5;
Console.WriteLine($"first.Value = {first.Value}, copy.Value = {copy.Value}, same object: {first == copy}");

Box twin = new Box(99);
Console.WriteLine($"first and twin have equal values: {first.Value == twin.Value}, but first == twin: {first == twin}");

second = new Box(1);                                // second now refers to another object
Console.WriteLine($"after reassigning second: first.Value = {first.Value}, second.Value = {second.Value}");

int a = 10;                                         // value types: the value itself is copied
int b = a;
b = 99;
Console.WriteLine($"int: a = {a}, b = {b}");

class Box
{
    public int Value;

    public Box(int value)
    {
        Value = value;
    }

    public Box Copy() => new Box(Value);
}
