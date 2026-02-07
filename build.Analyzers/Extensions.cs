using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BuildAnalyzers;

public static class Extensions
{
    public static string ToCamelCase(this string s) => $"{s[0].ToString().ToLower()}{s.Remove(0, 1)}";
    public static string ToPascalCase(this string s) => $"{s[0].ToString().ToUpper()}{s.Remove(0, 1)}";


    public static string Render<T>(this IEnumerable<T> source, Func<T, string> template, string separator = "", string openToken = "", string closeToken = "", bool renderEmpty = true)
    {
        if (!renderEmpty && source.Count() == 0)
            return "";
        return $"{openToken}{string.Join(separator, source.Select(template))}{closeToken}";
    }
    
}
