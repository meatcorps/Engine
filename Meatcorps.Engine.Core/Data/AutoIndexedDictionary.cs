namespace Meatcorps.Engine.Core.Data;

/// <summary>
/// Represents a dictionary with integer keys that can automatically assign the next available index when adding values.
/// </summary>
/// <typeparam name="T">The type of values stored in the dictionary.</typeparam>
/// <remarks>
/// Keys are managed as integer indexes. When a value is added without specifying a key, the dictionary assigns key 0 if it is empty, or one greater than the current highest key.
/// </remarks>
public class AutoIndexedDictionary<T> : Dictionary<int, T>
{
    /// <summary>
    /// Adds the specified value using the next available integer index as the key.
    /// </summary>
    /// <param name="value">The value to add to the dictionary.</param>
    public int Add(T value)
    {
        if (Count == 0)
        {
            Add(0, value);
            return 0;
        }

        var highestIndex = this.Keys.Max() + 1;
        Add(highestIndex, value);
        return highestIndex;
    }
}