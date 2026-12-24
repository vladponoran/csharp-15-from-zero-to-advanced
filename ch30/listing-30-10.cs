// Listing 30.10: INotifyPropertyChanged, the event that user interfaces listen to
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var invoice = new Invoice();
invoice.PropertyChanged += (sender, e) =>
{
    var source = (Invoice)sender!;
    Console.WriteLine($"  {e.PropertyName} changed; the screen redraws the total: {source.Total:0.00}");
};

invoice.Customer = "Ana";
invoice.Quantity = 3;
invoice.Quantity = 3;                                  // the same value: no event
invoice.UnitPrice = 12.5m;
invoice.Customer = "Ana Pop";

INotifyPropertyChanged observable = invoice;           // what a framework sees: only the interface
observable.PropertyChanged += (sender, e) => Console.WriteLine($"  framework: refresh {e.PropertyName}");
invoice.Quantity = 4;

public sealed class Invoice : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Customer
    {
        get;
        set => SetField(ref field, value);
    } = "";

    public int Quantity
    {
        get;
        set
        {
            if (SetField(ref field, value))
            {
                OnPropertyChanged(nameof(Total));      // a computed property changes as well
            }
        }
    }

    public decimal UnitPrice
    {
        get;
        set
        {
            if (SetField(ref field, value))
            {
                OnPropertyChanged(nameof(Total));
            }
        }
    }

    public decimal Total => Quantity * UnitPrice;

    private bool SetField<T>(ref T storage, T value, [CallerMemberName] string property = "")
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
        {
            return false;
        }
        storage = value;
        OnPropertyChanged(property);
        return true;
    }

    private void OnPropertyChanged(string property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
}
