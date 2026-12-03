using System.Runtime.Intrinsics.X86;

namespace Static.Models;

public static class StringExtensions
{
    public static bool IsBlank(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return true;
    }

    public static string RemoveSpaces(this string value)
    {
        if (value == null) 
            return "";

        return value.Replace(" ", "");
    }

    public static string ToInitials(this string value)
    {
        if (string.IsNullOrWhiteSpace(value)) 
            return "";

        string result = "";
        string[] words = value.Split(' ');

        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
            {
                result += char.ToUpper(words[i][0]);
            }
        }

        return result;
    }
}