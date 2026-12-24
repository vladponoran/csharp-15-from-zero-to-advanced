// Listing 15.30: Members/Member.cs, a class in a second namespace
namespace Lending.Members;

public class Member(string name)
{
    public string Name { get; } = name;
    public int LoanCount { get; internal set; }
}
