// Listing 38.21: what the compiler says about async streams (build only)
#pragma warning disable CS8321                                         // local functions that nobody calls
using System.Runtime.CompilerServices;

IAsyncEnumerable<int> Plain() { yield return 1; }                                      // no async
async IAsyncEnumerable<int> NoYield() { await Task.Delay(1); }                         // no yield
async IAsyncEnumerable<int> Returns() { await Task.Delay(1); return new[] { 1, 2 }; }  // return instead of yield return
async Task<IAsyncEnumerable<int>> InTask() { await Task.Delay(1); yield return 1; }    // a task of a stream
async IEnumerable<int> Ordinary() { await Task.Delay(1); yield return 1; }             // the synchronous interface
async IAsyncEnumerable<int> InTry() { try { await Task.Delay(1); yield return 1; } catch (IOException) { } }
Func<IAsyncEnumerable<int>> lambda = async () => { await Task.Delay(1); yield return 1; };
async IAsyncEnumerable<int> Forgotten(CancellationToken token) { await Task.Delay(1, token); yield return 1; }
async IAsyncEnumerable<int> Twice([EnumeratorCancellation] CancellationToken a, [EnumeratorCancellation] CancellationToken b) { await Task.Delay(1, a); yield return 1; }
void Consume() { await foreach (int n in Forgotten(default)) { } }                     // not async
