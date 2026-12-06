using System.Buffers;
using System.Runtime.CompilerServices;

namespace Meatcorps.Engine.Ecs.Data;

public class FastUnorderedList<T>: IDisposable
{
    private readonly bool _autoResize;
    private readonly bool _clear;
    public int Count { get; private set; }
    private T[] _data;
    private bool _disposed;

    public FastUnorderedList(int capacity, bool autoResize, bool clear = false)
    {
        _autoResize = autoResize;
        _clear = clear;
        _data = ArrayPool<T>.Shared.Rent(capacity);
        
        if (clear)
            Array.Clear(_data, 0, capacity);
        
    }

    public ReadOnlySpan<T> Range(int index, int count)
    {
        if (index + count > Count)
            return default;
        
        return _data.AsSpan(index, count);
    }

    public ref T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref _data[index];
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(T item)
    {
        if (Count >= _data.Length) 
        {
            if (!_autoResize)
                return;
            
            var newArray = ArrayPool<T>.Shared.Rent(_data.Length * 2);
            Array.Copy(_data, 0, newArray, 0, Count);
            ArrayPool<T>.Shared.Return(_data);
            _data = newArray;
        }
        _data[Count++] = item;
    }

    public void EnsureCapacity(int capacity)
    {
        if (capacity <= _data.Length)
            return;
        
        var newArray = ArrayPool<T>.Shared.Rent(capacity);
        Array.Copy(_data, 0, newArray, 0, Count);
        ArrayPool<T>.Shared.Return(_data);
        _data = newArray;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void AddUnsafe(T item)
    {
        _data[Count++] = item;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
            return;
        
        Count--;
        _data[index] = _data[Count];
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Remove(T item)
    {
        var index = Array.IndexOf(_data, item, 0, Count);
        if (index == -1)
            return;
        
        RemoveAt(index);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RemoveAtUnSafe(int index)
    {
        Count--;
        _data[index] = _data[Count];
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RemoveUnSafe(T item)
    {
        var index = Array.IndexOf(_data, item, 0, Count);
        
        RemoveAtUnSafe(index);
    }

    public void RemoveLast()
    {
        if (Count == 0)
            return;
        Count--;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Swap(int index1, int index2)
    {
        // ReSharper disable once SwapViaDeconstruction
        var tmp = _data[index1];
        _data[index1] = _data[index2];
        _data[index2] = tmp;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(T item)
    {
        return Array.IndexOf(_data, item, 0, Count) != -1;
    }
    
    public void Sort(IComparer<T> comparer)
    {
        Array.Sort(_data, 0, Count, comparer);
    }
    
    public void Sort()
    {
        Array.Sort(_data, 0, Count);
    }
    
    public void Reverse()
    {
        Array.Reverse(_data, 0, Count);
    }
    
    public void CopyTo(ref T[] array, int arrayIndex)
    {
        Array.Copy(_data, 0, array, arrayIndex, Count);
    }
    
    public void CopyFrom(FastUnorderedList<T> array, int arrayIndex = 0)
    {
        if (arrayIndex > array.Count)
            throw new ArgumentOutOfRangeException(nameof(arrayIndex));
        
        EnsureCapacity(array.Count - arrayIndex);
        Array.Copy(array.ToArray, 0, _data, arrayIndex, array.Count - arrayIndex);
        Count = array.Count - arrayIndex;
    }
    
    public Span<T> AsSpan => _data.AsSpan(0, Count);
    public T[] ToArray => _data;

    public void Iterate<TIterator>(ref TIterator iterator)
        where TIterator : struct, IFastListIterator<T>
    {
        var index = 0;
        while (index < Count)
        {
            if (iterator.Next(index, ref _data[index]))
                index++;
            else
            {
                RemoveAt(index);
            }
        }
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        Count = 0;
    }
    
    public void Dispose()
    {
        if (_disposed)
            return;

        ArrayPool<T>.Shared.Return(_data, clearArray: _clear);
        Count = 0;
        _disposed = true;
    }
}

public interface IFastListIterator<T>
{
    bool Next(int id, ref T item);
}
