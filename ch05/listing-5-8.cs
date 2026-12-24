// Listing 5.8: bitwise and shift operators
byte a = 0b1100_1010;
byte b = 0b1010_0110;

Console.WriteLine($"a      = {a:B8}");
Console.WriteLine($"b      = {b:B8}");
Console.WriteLine($"a & b  = {a & b:B8}");
Console.WriteLine($"a | b  = {a | b:B8}");
Console.WriteLine($"a ^ b  = {a ^ b:B8}");
Console.WriteLine($"~a     = {(byte)~a:B8}");
Console.WriteLine($"a << 2 = {(byte)(a << 2):B8}");
Console.WriteLine($"a >> 2 = {a >> 2:B8}");

Console.WriteLine($"1 << 10 = {1 << 10}");
Console.WriteLine($"100 >> 1 = {100 >> 1}");

int negative = -16;
Console.WriteLine($"-16 >> 2  = {negative >> 2}");
Console.WriteLine($"-16 >>> 28 = {negative >>> 28}");

const int Read = 1, Write = 2, Execute = 4;
int permissions = Read | Write;
Console.WriteLine($"permissions = {permissions:B3}");
Console.WriteLine($"can write: {(permissions & Write) != 0}, can execute: {(permissions & Execute) != 0}");
permissions |= Execute;
permissions &= ~Write;
Console.WriteLine($"after changes = {permissions:B3}");
