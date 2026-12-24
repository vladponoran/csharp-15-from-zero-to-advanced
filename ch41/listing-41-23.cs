// Listing 41.23: what the compiler says about files and streams
string path = "books.txt";

File file = new File(path);                                        // a static class: there are no objects
Stream stream = new Stream();                                      // abstract: the constructor is that of a derived class
string text = File.ReadAllLines(path);                             // an array, not a text
bool found = FileInfo.Exists;                                      // a property of an object
using string content = File.ReadAllText(path);                     // a text has nothing to close
foreach (string line in new StreamReader(path))                    // a reader is not a sequence
{
}
foreach (string line in File.ReadLinesAsync(path))                 // the await is missing
{
}

byte[] buffer = new byte[16];
using FileStream input = File.OpenRead(path);
input.Read(buffer, 0, 16);                                         // how many bytes were they?
using var reader = new StreamReader(path);
while (!reader.EndOfStream)                                        // may have to wait, and blocks the thread
{
    Console.WriteLine(await reader.ReadLineAsync());
}
