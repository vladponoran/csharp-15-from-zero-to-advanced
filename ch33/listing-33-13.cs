// Listing 33.13: mixing the synchronous and the asynchronous worlds (build only)
List<string> titles = ["Dune", "Emma", "Kim"];
IAsyncEnumerable<string> remote = titles.ToAsyncEnumerable();

foreach (string t in remote) { }                              // an async sequence needs await foreach
await foreach (string t in titles) { }                        // and an ordinary one needs plain foreach
List<string> list = remote.ToList();                          // the immediate operators end in Async
int count = remote.Count();                                   // CountAsync, awaited
var checkedTitles = titles.Where(async t => t.Length > 3);    // Enumerable.Where cannot await
