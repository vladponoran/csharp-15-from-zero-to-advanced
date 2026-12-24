// Listing 5.13: numeric promotions and constant conversions
uint u = 4_000_000_000;
int i = -3;
var mixed = u + i;
Console.WriteLine($"uint + int is {mixed.GetType().Name}: {mixed}");

byte b1 = 10, b2 = 20;
var sum = b1 + b2;
Console.WriteLine($"byte + byte is {sum.GetType().Name}");

short s = 1;
var product = s * 2L;
Console.WriteLine($"short * long is {product.GetType().Name}");

var real = 3 * 1.5f;
Console.WriteLine($"int * float is {real.GetType().Name}");

Console.WriteLine($"'a' + 'b' = {'a' + 'b'}, as text: {"" + 'a' + 'b'}");

const int Small = 100;
byte fromConstant = Small;
byte fromLiteral = 200;
Console.WriteLine($"byte from constants: {fromConstant}, {fromLiteral}");
