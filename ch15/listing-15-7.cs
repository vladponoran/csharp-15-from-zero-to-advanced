// Listing 15.7: classes cannot see the local functions and variables of the top-level code
int counter = 0;
Report("start");

void Report(string message)                         // a local function of the top-level code
{
    counter++;
    Console.WriteLine($"{counter}: {message}");
}

class Worker
{
    public void Run()
    {
        Report("working");                          // CS8801: Report belongs to the top-level code
        counter++;                                  // CS8801: so does counter
    }
}
