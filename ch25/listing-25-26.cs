// Listing 25.26: which numeric interfaces the built-in types implement
using System.Numerics;

Type[] interfaces =
[
    typeof(INumber<>), typeof(IBinaryInteger<>), typeof(IFloatingPoint<>), typeof(IFloatingPointIeee754<>),
    typeof(ISignedNumber<>), typeof(IUnsignedNumber<>), typeof(IMinMaxValue<>),
];
string[] headings = ["Number", "Binary", "Float", "IEEE754", "Signed", "Unsigned", "MinMax"];
Type[] types = [typeof(int), typeof(byte), typeof(long), typeof(double), typeof(decimal), typeof(Half), typeof(BigInteger), typeof(char)];
Type[][] implemented =                  // GetInterfaces on each typeof, in the same order as types
[
    typeof(int).GetInterfaces(), typeof(byte).GetInterfaces(), typeof(long).GetInterfaces(),
    typeof(double).GetInterfaces(), typeof(decimal).GetInterfaces(), typeof(Half).GetInterfaces(),
    typeof(BigInteger).GetInterfaces(), typeof(char).GetInterfaces(),
];

Console.WriteLine($"{"",-11}{string.Join("", Padded(headings))}".TrimEnd());
for (int t = 0; t < types.Length; t++)
{
    string[] marks = new string[interfaces.Length];
    for (int i = 0; i < interfaces.Length; i++)
    {
        marks[i] = Implements(implemented[t], interfaces[i]) ? "yes" : "-";
    }
    Console.WriteLine($"{types[t].Name,-11}{string.Join("", Padded(marks))}".TrimEnd());
}

static bool Implements(Type[] faces, Type genericInterface)
{
    foreach (Type face in faces)
    {
        if (face.IsGenericType && face.GetGenericTypeDefinition() == genericInterface)
        {
            return true;
        }
    }
    return false;
}

static string[] Padded(string[] cells)
{
    var result = new string[cells.Length];
    for (int i = 0; i < cells.Length; i++)
    {
        result[i] = $"{cells[i],-9}";
    }
    return result;
}
