// Listing 21.29: optional, params and in parameters in indexers
Timetable week = new Timetable();
week["Mon", 9] = "C#";                         // the hour is given
week["Mon"] = "Reading";                       // the hour takes its default, 8
week["Tue", 10] = "SQL";
Console.WriteLine($"Mon 8: {week["Mon"]}, Mon 9: {week["Mon", 9]}, Tue 10: {week["Tue", 10]}, Wed 8: {week["Wed"] ?? "-"}");
Console.WriteLine($"busy on Mon, Tue, Wed: {week[["Mon", "Tue", "Wed"]]}");   // a collection expression
Console.WriteLine($"busy on Mon, Tue:      {week["Mon", "Tue"]}");             // params: a list of arguments

class Timetable
{
    private readonly string?[,] slots = new string?[7, 24];
    private static readonly string[] Days = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    public string? this[in string day, int hour = 8]
    {
        get => slots[DayIndex(day), hour];
        set => slots[DayIndex(day), hour] = value;
    }

    public int this[params string[] days]
    {
        get
        {
            int busy = 0;
            foreach (string day in days)
                for (int hour = 0; hour < 24; hour++)
                    if (slots[DayIndex(day), hour] is not null) busy++;
            return busy;
        }
    }

    private static int DayIndex(string day)
    {
        int index = Array.IndexOf(Days, day);
        return index >= 0 ? index : throw new ArgumentOutOfRangeException(nameof(day), day, "Unknown day.");
    }
}
