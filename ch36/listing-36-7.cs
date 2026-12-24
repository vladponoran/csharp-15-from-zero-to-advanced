// Listing 36.7: the same two jobs, first with threads, then with tasks
string text = "It is a truth universally acknowledged that a single man must be in want of a wife";

// With threads: variables for the results, variables for the errors, and a catch in every thread
int words = 0;
int year = 0;
Exception? yearError = null;
var counter = new Thread(() => words = CountWords(text));
var parser = new Thread(() =>
{
    try
    {
        year = ParseYear("MDCCCXIII");
    }
    catch (Exception e)
    {
        yearError = e;                            // an exception that left the thread would end the process
    }
});
counter.Start();
parser.Start();
counter.Join();
parser.Join();
Console.WriteLine($"threads: {words} words; {(yearError is null ? $"year {year}" : $"error: {yearError.Message}")}");

// With tasks: the task carries the result, or the exception
Task<int> wordsTask = Task.Run(() => CountWords(text));
Task<int> yearTask = Task.Run(() => ParseYear("MDCCCXIII"));
Console.WriteLine($"tasks:   {wordsTask.Result} words");
try
{
    Console.WriteLine($"year {yearTask.Result}");
}
catch (AggregateException e)
{
    Console.WriteLine($"tasks:   error: {e.InnerException!.Message}");
}
Console.WriteLine($"         {wordsTask.Status}, {yearTask.Status}");

static int CountWords(string text) => text.Split(' ').Length;
static int ParseYear(string text) => int.Parse(text);
