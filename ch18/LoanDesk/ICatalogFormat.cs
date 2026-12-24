namespace LoanDesk;

// A format for the printed catalog. Formats have no state, so all their members are static.
public interface ICatalogFormat
{
    static abstract string Header { get; }
    static abstract string Row(ILoanable item);
    static virtual string Footer(int count) => $"{count} items";
}

public sealed class TextFormat : ICatalogFormat
{
    public static string Header => $"{"Id",-8}{"Title",-22}{"Days",5}  Status";
    public static string Row(ILoanable item) => $"{item.Id,-8}{item.Title,-22}{item.LoanDays,5}  {item.Status()}";
}

public sealed class CsvFormat : ICatalogFormat
{
    public static string Header => "id,title,days,status";
    public static string Row(ILoanable item) => $"{item.Id},\"{item.Title}\",{item.LoanDays},\"{item.Status()}\"";
    public static string Footer(int count) => "";   // a CSV file ends with its last row
}
