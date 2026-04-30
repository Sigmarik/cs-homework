namespace Containers;

public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        // Damn it feels nice to write code that would be heretical if it was
        // in C++ but is OK because of C#'s implicit memory management.
        // Maybe I should use C# as my comfort language. The tool I can use
        // to write small passion projects and prototypes where mastery over the
        // language is not as important and I can afford to make mistakes and
        // use practice as an opportunity to learn.
        HashSet<T> seen = new HashSet<T>();
        List<T> result = new List<T>();
        foreach (T item in source)
        {
            if (seen.Add(item))
            {
                result.Add(item);
            }
        }
        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        Dictionary<TKey, List<TValue>> groups = new Dictionary<TKey, List<TValue>>();
        foreach (TValue value in source)
        {
            TKey key = keySelector(value);
            if (!groups.TryGetValue(key, out List<TValue>? list))
            {
                list = new List<TValue>();
                groups[key] = list;
            }
            list.Add(value);
        }
        return groups;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        Dictionary<TKey, TValue> merged = new Dictionary<TKey, TValue>(first);
        foreach (KeyValuePair<TKey, TValue> pair in second)
        {
            if (merged.TryGetValue(pair.Key, out TValue existingValue))
            {
                merged[pair.Key] = conflictResolver(existingValue, pair.Value);
            }
            else
            {
                merged.Add(pair.Key, pair.Value);
            }
        }
        return merged;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source == null || source.Count == 0)
            throw new InvalidOperationException("Source collection is empty.");

        T maxElement = source[0];
        TKey maxKey = selector(maxElement);
        for (int index = 1; index < source.Count; index++)
        {
            T current = source[index];
            TKey currentKey = selector(current);
            if (currentKey.CompareTo(maxKey) > 0)
            {
                maxElement = current;
                maxKey = currentKey;
            }
        }
        return maxElement;
    }
}