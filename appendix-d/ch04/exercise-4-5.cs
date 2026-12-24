// Exercise 4.5 (solution): one number, three literals
int asDecimal = 2026;
int asHex = 0x7EA;
int asBinary = 0b111_1110_1010;
Console.WriteLine($"{asDecimal} {asHex} {asBinary}");
Console.WriteLine($"All equal: {asDecimal == asHex && asHex == asBinary}");
