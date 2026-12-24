using System.Reflection;
using Parcels;
using Parcels.Files;

foreach (Parcel parcel in ParcelFile.Read(new StringReader("Ana;RO;80")))
{
    Console.WriteLine($"{parcel.Receiver}: {PriceList.For(parcel)} euros");
}
string version = typeof(Parcel).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
Console.WriteLine($"with version {version} of the price list");
