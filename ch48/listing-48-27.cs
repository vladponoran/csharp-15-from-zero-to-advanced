// Listing 48.27: regions and conditions are boxes: one inside the other, or side by side
#region Fines
#if DEBUG
Console.WriteLine("a condition inside a region");
#endif
#endregion

#if DEBUG
#region Test data
Console.WriteLine("a region inside a condition");
#endregion
#endif

#region Loans
#if DEBUG
#endregion
Console.WriteLine("crossed: refused");
#endif
