// Listing 48.11: almost anything may stand in the skipped part
Console.WriteLine("start");

#if NEVER
This is not C#, and nobody minds: 'x' "y  /* ) }
int days = "fourteen";
#error never reported
#warning never reported either
#define ALSO_NEVER
#if ALSO_NEVER
an inner #if with its own #endif
#endif
still in the skipped part
#endif

Console.WriteLine("end");
