// Listing 48.4: what #define does not accept
#define PRICE 9.50
#define MAX(a, b)
#define true
#define
#define IN-STOCK
using System.Text;
#define TOO_LATE
#undef DEBUG

Console.WriteLine(new StringBuilder("never built"));
