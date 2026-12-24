// Listing 4.2: the integer types and their limits
Console.WriteLine($"sbyte  {sizeof(sbyte)} byte(s)  {sbyte.MinValue,27} to {sbyte.MaxValue}");
Console.WriteLine($"byte   {sizeof(byte)} byte(s)  {byte.MinValue,27} to {byte.MaxValue}");
Console.WriteLine($"short  {sizeof(short)} byte(s)  {short.MinValue,27} to {short.MaxValue}");
Console.WriteLine($"ushort {sizeof(ushort)} byte(s)  {ushort.MinValue,27} to {ushort.MaxValue}");
Console.WriteLine($"int    {sizeof(int)} byte(s)  {int.MinValue,27} to {int.MaxValue}");
Console.WriteLine($"uint   {sizeof(uint)} byte(s)  {uint.MinValue,27} to {uint.MaxValue}");
Console.WriteLine($"long   {sizeof(long)} byte(s)  {long.MinValue,27} to {long.MaxValue}");
Console.WriteLine($"ulong  {sizeof(ulong)} byte(s)  {ulong.MinValue,27} to {ulong.MaxValue}");
Console.WriteLine($"nint   {IntPtr.Size} byte(s)  {nint.MinValue,27} to {nint.MaxValue}");
Console.WriteLine($"nuint  {UIntPtr.Size} byte(s)  {nuint.MinValue,27} to {nuint.MaxValue}");
Console.WriteLine($"Int128  maximum: {Int128.MaxValue}");
Console.WriteLine($"UInt128 maximum: {UInt128.MaxValue}");
