// Challenge 29: a pipeline of middleware built from higher-order delegates
var pipeline = new PipelineBuilder()
    .Use(next => request =>                                    // logging around everything
    {
        Console.WriteLine($"-> {request.Path}");
        Response response = next(request);
        Console.WriteLine($"<- {response.Status}");
        return response;
    })
    .Use(next => request =>                                    // short-circuit: never calls next
        request.Path.StartsWith("/admin") && request.User is null ? new Response(401, "sign in first") : next(request))
    .Use(next => request =>                                    // changes the request for the stages after it
        next(request with { Path = request.Path.ToLowerInvariant() }))
    .Build(request => request.Path switch                      // the end of the pipeline
    {
        "/books" => new Response(200, "Dune, Emma, Walden"),
        "/admin/stats" => new Response(200, $"stats for {request.User}"),
        _ => new Response(404, $"nothing at {request.Path}"),
    });

Request[] requests = [new("/BOOKS", null), new("/admin/stats", null), new("/admin/stats", "Ana"), new("/films", "Ion")];
foreach (Request request in requests)
{
    Response response = pipeline(request);
    Console.WriteLine($"   {response.Status} {response.Body}");
}

record Request(string Path, string? User);
record Response(int Status, string Body);

delegate Response Handler(Request request);

sealed class PipelineBuilder
{
    private readonly List<Func<Handler, Handler>> stages = [];

    public PipelineBuilder Use(Func<Handler, Handler> stage)
    {
        ArgumentNullException.ThrowIfNull(stage);
        stages.Add(stage);
        return this;
    }

    public Handler Build(Handler end)
    {
        Handler current = end;
        for (int i = stages.Count - 1; i >= 0; i--)            // wrap from the last stage to the first
        {
            current = stages[i](current);
        }
        return current;
    }
}
