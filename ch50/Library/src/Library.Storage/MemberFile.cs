using System.Collections.Immutable;
using System.Globalization;

namespace Library;

// The members, one on each line: 1;Ana
public static class MemberFile
{
    public static Result<ImmutableArray<Member>> Load(string path)
    {
        var members = new MemberList();
        foreach (var (index, line) in File.ReadLines(path).Index())
        {
            if (Fields.Split(line).Value is not (ImmutableArray<string> and [var number, var name])
                || !int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out int id)
                || members.Any(member => member.Id == id))
            {
                return new Problem($"{Path.GetFileName(path)}, line {index + 1}: '{line}' is not a new member");
            }
            members.Add(new Member(id, name));
        }
        return members.ToImmutableArray();
    }
}
