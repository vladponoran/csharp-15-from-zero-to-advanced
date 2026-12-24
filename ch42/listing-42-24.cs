// Listing 42.24: a classifier of our own, for every Result<T>
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { TypeClassifiers = { new ResultClassifier() } };
Result<Book> good = new Book("Dune", 1965), bad = new Problem("no such book");
Result<int> number = 7;
Console.WriteLine($"{JsonSerializer.Serialize(good, options)}  {JsonSerializer.Serialize(bad, options)}  {JsonSerializer.Serialize(number, options)}");

foreach (string json in new[] { """{"title":"Emma","year":1815}""", """{"message":"the server is tired"}""", "null" })
{
    Console.WriteLine($"{json,-36} {JsonSerializer.Deserialize<Result<Book>>(json, options) switch
    {
        Book book => $"a book: {book.Title}",
        Problem problem => $"a problem: {problem.Message}",
        null => "nothing",
    }}");
}
Console.WriteLine($"{"8",-36} {JsonSerializer.Deserialize<Result<int>>("8", options).Value}");

record Book(string Title, int Year);
record Problem(string Message);
union Result<T>(T, Problem) where T : notnull;

// An object whose first property is called message is a Problem, everything else is a T.
sealed class ResultClassifier : JsonTypeClassifierFactory
{
    public override bool CanClassify(JsonTypeClassifierContext context) =>
        context.DeclaringType.IsGenericType && context.DeclaringType.GetGenericTypeDefinition() == typeof(Result<>);

    public override JsonTypeClassifier CreateJsonClassifier(JsonTypeClassifierContext context, JsonSerializerOptions options)
    {
        Type other = context.UnionCases.Select(c => c.CaseType).First(t => t != typeof(Problem));
        return (ref Utf8JsonReader reader) =>
            reader.TokenType == JsonTokenType.StartObject && reader.Read() && reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("message"u8)
                ? typeof(Problem)
                : other;
    }
}
