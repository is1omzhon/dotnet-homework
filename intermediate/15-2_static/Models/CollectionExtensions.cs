using System;
using System.Collections.Generic;

namespace Static.Models;

public static class CollectionExtensions
{
    public static bool HasItems<T>(this List<T>? items)
    {
        if (items == null) 
            return false;
        
        return items.Count > 0;
    }

    public static int CountGreaterThan(this List<int> numbers, int value)
    {
        if (numbers == null)
             return 0;

        int count = 0;
        for (int i = 0; i < numbers.Count; i++)
        {
            if (numbers[i] > value)
            {
                count++;
            }
        }
        return count;
    }
}