// Exercise 23.3: bits as an indexer
int flags = 0;
flags[0] = true;                                 // the ref receiver: flags itself changes
flags[3] = true;
flags[5] = true;
Console.WriteLine($"{flags.ToBinary(8)} = {flags}, bits set: {flags.BitCount}");
flags[3] = false;
Console.WriteLine($"{flags.ToBinary(8)} = {flags}, bit 3: {flags[3]}, bit 5: {flags[5]}");

int copy = flags;
copy[1] = true;                                  // changes copy only
Console.WriteLine($"flags {flags.ToBinary(8)}, copy {copy.ToBinary(8)}");

int negative = -1;
Console.WriteLine($"-1 has {negative.BitCount} bits set, bit 31: {negative[31]}");

static class BitExtensions
{
    extension(ref int number)
    {
        public bool this[int bit]
        {
            get
            {
                ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)bit, 31u, nameof(bit));
                return (number & (1 << bit)) != 0;
            }
            set
            {
                ArgumentOutOfRangeException.ThrowIfGreaterThan((uint)bit, 31u, nameof(bit));
                number = value ? number | (1 << bit) : number & ~(1 << bit);
            }
        }
    }

    extension(int value)
    {
        public int BitCount
        {
            get
            {
                int count = 0;
                for (int bit = 0; bit < 32; bit++)
                {
                    if ((value & (1 << bit)) != 0) count++;
                }
                return count;
            }
        }

        public string ToBinary(int width)
        {
            string result = "";
            for (int bit = width - 1; bit >= 0; bit--)
            {
                result += (value & (1 << bit)) != 0 ? '1' : '0';
            }
            return result;
        }
    }
}
