// Exercise 4.1 (solution): copy or share?
string[] names = ["Ana", "Ion"];
string[] copy = names;
copy[1] = "Maria";
int n = names.Length;
int m = n;
m = 10;
Console.WriteLine($"{names[1]} {n} {m}");
