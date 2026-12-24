// Listing 15.10: what the compiler refuses when a static class is used like an object
Units units = new Units();                          // CS0723 and CS0712
Units[] many = [];                                  // CS0719
Console.WriteLine(Units.Scale(2));                  // fine: through the class name

static class Units
{
    public static double Scale(double value) => value * 2;
}
