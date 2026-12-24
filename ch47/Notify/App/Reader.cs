using System.ComponentModel;
using Notify;

namespace App;

public sealed partial class Reader : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    [Notify]
    public partial string Name { get; set; } = "";

    [Notify]
    public partial int Loans { get; set; }

    [Notify]
    public partial DateOnly? LastVisit { get; set; }
}
