// Exercise 49.4: a class that no test can use
new VisitorReport().Print();

public class VisitorReport
{
    public void Print()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");
        int count = 0;
        foreach (string line in File.ReadLines("visitors.txt"))        // for example "2027-03-01 Ana"
        {
            if (line.StartsWith(today))
            {
                count++;
            }
        }
        Console.WriteLine($"{today}: {count} visitor{(count == 1 ? "" : "s")}");
    }
}
