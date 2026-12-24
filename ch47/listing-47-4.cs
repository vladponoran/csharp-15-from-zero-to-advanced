// Listing 47.4: a type as one writes it in C#
Console.WriteLine(typeof(Dictionary<string, List<int?>>).ToCSharp());
Console.WriteLine(typeof((DateOnly, decimal[])).ToCSharp());
Console.WriteLine(typeof(Func<,>).ToCSharp());
Console.WriteLine(typeof(int[][,]).ToCSharp());
Console.WriteLine(typeof(Shelf<string>.Place).ToCSharp());
Console.WriteLine(new Dictionary<string, int>().Where(pair => pair.Value > 0).GetType().ToCSharp());

class Shelf<T>
{
    public class Place;
}

static class TypeNames
{
    private static readonly Dictionary<Type, string> keywords = new()
    {
        [typeof(object)] = "object", [typeof(string)] = "string", [typeof(bool)] = "bool", [typeof(char)] = "char",
        [typeof(byte)] = "byte", [typeof(sbyte)] = "sbyte", [typeof(short)] = "short", [typeof(ushort)] = "ushort",
        [typeof(int)] = "int", [typeof(uint)] = "uint", [typeof(long)] = "long", [typeof(ulong)] = "ulong",
        [typeof(nint)] = "nint", [typeof(nuint)] = "nuint",
        [typeof(float)] = "float", [typeof(double)] = "double", [typeof(decimal)] = "decimal", [typeof(void)] = "void",
    };

    extension(Type type)
    {
        public string ToCSharp()
        {
            if (keywords.TryGetValue(type, out string? keyword))
            {
                return keyword;
            }
            if (Nullable.GetUnderlyingType(type) is Type inner)
            {
                return $"{inner.ToCSharp()}?";
            }
            if (type.IsArray)
            {
                // int[][,] is an array of int[,]: the brackets of the outer array come first
                string brackets = "";
                while (type.IsArray)
                {
                    brackets += $"[{new string(',', type.GetArrayRank() - 1)}]";
                    type = type.GetElementType()!;
                }
                return type.ToCSharp() + brackets;
            }
            return type.IsGenericParameter ? type.Name : Generic(type, type.GetGenericArguments());
        }
    }

    // A nested type also has the arguments of the types around it, and the outermost type takes the first ones
    private static string Generic(Type type, Type[] arguments)
    {
        string outer = "";
        int used = 0;
        if (type.DeclaringType is Type around)
        {
            used = around.GetGenericArguments().Length;
            outer = Generic(around, arguments[..used]) + ".";
        }
        string name = type.Name.Split('`')[0];
        return arguments.Length == used ? outer + name
            : $"{outer}{name}<{string.Join(", ", arguments[used..].Select(argument => argument.ToCSharp()))}>";
    }
}
