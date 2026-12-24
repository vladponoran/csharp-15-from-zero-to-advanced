// Listing 11.5: errors with nullable value types
bool? unknown = null;
int? count = 5;
int[]? data = [1, 2];
if (unknown)                                        // CS0266
{
    Console.WriteLine("yes");
}
bool both = unknown && true;                        // CS0019
int plain = count;                                  // CS0266
data?[0]++;                                         // CS1059
