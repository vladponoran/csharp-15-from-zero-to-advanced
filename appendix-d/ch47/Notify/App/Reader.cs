using System.ComponentModel;
using Notify;

namespace App;

public sealed partial class Reader : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    [Notify(nameof(FullName), nameof(Initials))]
    public partial string FirstName { get; set; } = "";

    [Notify(nameof(FullName), nameof(Initials))]
    public partial string LastName { get; set; } = "";

    [Notify]
    public partial int Loans { get; set; }

    public string FullName => $"{FirstName} {LastName}";
    public string Initials => $"{FirstName[0]}{LastName[0]}";
}
