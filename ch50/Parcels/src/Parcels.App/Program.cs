using System.Globalization;
using System.Reflection;
using Parcels;
using Parcels.Files;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var today = new StringReader("""
    Ana;RO;80
    Ion;MD;900
    Mara;IT;2300
    """);
foreach (Parcel parcel in ParcelFile.Read(today))
{
    Console.WriteLine($"{parcel.Receiver,-5} {parcel.Country}  {PriceList.For(parcel),6:0.00}");
}

// One assembly per project
foreach (Assembly assembly in (Assembly[])[typeof(Program).Assembly, typeof(ParcelFile).Assembly, typeof(Parcel).Assembly])
{
    var needs = assembly.GetReferencedAssemblies().Select(name => name.Name!).Order(StringComparer.Ordinal);
    Console.WriteLine($"{assembly.GetName().Name} {assembly.GetName().Version} needs {string.Join(", ", needs)}");
}
