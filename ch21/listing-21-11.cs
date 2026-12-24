// Listing 21.11: comparing arrays by their contents
using System.Collections;

int[] first = [1, 2, 3];
int[] second = [1, 2, 3];
int[] other = [1, 2, 4];

Console.WriteLine($"==: {first == second}, Equals: {first.Equals(second)}");

IEqualityComparer structural = StructuralComparisons.StructuralEqualityComparer;
Console.WriteLine($"structural Equals: {structural.Equals(first, second)}, with other: {structural.Equals(first, other)}");
Console.WriteLine($"structural hash codes equal: {structural.GetHashCode(first) == structural.GetHashCode(second)}");

IStructuralEquatable asStructural = first;
Console.WriteLine($"IStructuralEquatable.Equals: {asStructural.Equals(second, EqualityComparer<int>.Default)}");

string[] lower = ["dune", "emma"];
string[] upper = ["DUNE", "EMMA"];
IStructuralEquatable words = lower;
Console.WriteLine($"ignoring case: {words.Equals(upper, StringComparer.OrdinalIgnoreCase)}");

int[][] nested1 = [[1, 2], [3]];
int[][] nested2 = [[1, 2], [3]];
Console.WriteLine($"nested arrays: {structural.Equals(nested1, nested2)}");

IStructuralComparable ordered = first;
Console.WriteLine($"structural order, first vs other: {ordered.CompareTo(other, Comparer<int>.Default)}");

// structural comparison works element by element, and boxes every int
long before = GC.GetAllocatedBytesForCurrentThread();
structural.Equals(first, second);
Console.WriteLine($"bytes allocated by one structural comparison: {GC.GetAllocatedBytesForCurrentThread() - before}");
