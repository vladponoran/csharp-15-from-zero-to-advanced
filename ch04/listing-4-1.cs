// Listing 4.1: value types copy the value, reference types copy the reference
int a = 10;
int b = a;          // b gets a copy of the value 10
b = 20;
Console.WriteLine($"a = {a}, b = {b}");

int[] first = [1, 2, 3];
int[] second = first;   // second gets a copy of the reference: same array
second[0] = 99;
Console.WriteLine($"first[0] = {first[0]}, second[0] = {second[0]}");

Console.WriteLine($"int is a value type:   {typeof(int).IsValueType}");
Console.WriteLine($"int[] is a value type: {typeof(int[]).IsValueType}");
Console.WriteLine($"string is a value type: {typeof(string).IsValueType}");
