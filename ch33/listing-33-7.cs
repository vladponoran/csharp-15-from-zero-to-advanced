// Listing 33.7: lambdas that cannot become expression trees (build only)
using System.Linq.Expressions;

int count = 0;
Expression<Func<int, int>> statements = x => { return x + 1; };     // a block body
Expression<Func<int, int>> assignment = x => count = x;             // an assignment
Expression<Func<string?, int?>> nullSafe = s => s?.Length;          // the null-conditional operator
Expression<Func<int, (int, int)>> tuple = x => (x, x * 2);          // a tuple literal
Expression<Func<int[], int>> fromEnd = a => a[^1];                  // an index from the end
Func<int, int> fine = x => { return x + 1; };                       // as a delegate, all of these compile
