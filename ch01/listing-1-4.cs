// Listing 1.4: C# keywords are names for .NET types
Console.WriteLine(typeof(int).FullName);
Console.WriteLine(typeof(string).FullName);
Console.WriteLine(typeof(double).FullName);

int a = 42;
System.Int32 b = 42;
Console.WriteLine(a == b);

Console.WriteLine(typeof(Console).Assembly.GetName().Name);
Console.WriteLine(typeof(int).Assembly.GetName().Name);
