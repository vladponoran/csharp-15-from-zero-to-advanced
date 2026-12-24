// Listing 32.13: join clauses that the compiler refuses (build only)
Member[] members = [new(1, "Ana")];
Loan[] loans = [new(1, "Dune")];

var swapped = from m in members join l in loans on l.MemberId equals m.Id select l.Title;
var outerOnRight = from m in members join l in loans on m.Id equals l.MemberId + m.Id select l.Title;
var mixedTypes = from m in members join l in loans on m.Id equals l.Title select l.Title;
var lostVariable = from m in members join l in loans on m.Id equals l.MemberId into theirs select l.Title;

record Member(int Id, string Name);
record Loan(int MemberId, string Title);
