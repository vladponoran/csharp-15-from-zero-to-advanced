// Listing 15.11: what the compiler refuses in declarations: static classes, static init and static required
Console.WriteLine(Units.Scale(2));

static class Units
{
    public Units() { }                              // CS0710

    public int Count;                               // CS0708

    public double Convert(double value) => value;   // CS0708

    public static double Scale(double value) => value * 2;   // fine
}

class Report
{
    private Units? source;                          // CS0723

    public static void Describe(Units units) { }    // CS0721

    public static Units Create() => null!;          // CS0722
}

class Settings
{
    public static int Scale { get; init; } = 1;     // CS8856: init belongs to the creation of an object

    public static required string Unit { get; set; }   // CS0106: so does required
}
