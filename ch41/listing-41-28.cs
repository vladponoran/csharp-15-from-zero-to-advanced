// Listing 41.28: a character that is cut in two by the end of the buffer
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var stream = new MemoryStream(Encoding.UTF8.GetBytes("Ionuț plătește 5 €"));

Console.WriteLine($"GetString for each block: {ReadInBlocks((buffer, read) => Encoding.UTF8.GetString(buffer, 0, read))}");

Decoder decoder = Encoding.UTF8.GetDecoder();                      // remembers the beginning of an unfinished character
char[] chars = new char[16];
Console.WriteLine($"one Decoder for all:      {ReadInBlocks((buffer, read) => new string(chars, 0, decoder.GetChars(buffer, 0, read, chars, 0)))}");

stream.Position = 0;
Console.WriteLine($"StreamReader:             {new StreamReader(stream).ReadToEnd()}");

string ReadInBlocks(Func<byte[], int, string> decode)
{
    stream.Position = 0;
    var text = new StringBuilder();
    byte[] buffer = new byte[5];
    int read;
    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
    {
        text.Append(decode(buffer, read));
    }
    return text.ToString();
}
