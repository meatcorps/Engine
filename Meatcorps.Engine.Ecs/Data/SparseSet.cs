using System.Buffers;
using System.Runtime.CompilerServices;

namespace Meatcorps.Engine.Ecs.Data;

public class SparseSet : ISparseSet, IDisposable
{
    private int[] _denseSet;
    private int _denseSetCount;
    private int[] _sparseSet;
    private int _lowestDirtyIndex = int.MaxValue;
    private int _highestDirtyIndex;
    private bool _isDisposed;

    public SparseSet(int capacity)
    {
        _denseSet   = ArrayPool<int>.Shared.Rent(256);
        _sparseSet  = ArrayPool<int>.Shared.Rent(capacity);
        for (int i = 0; i < _sparseSet.Length; i++)
            _sparseSet[i] = -1;
    }

    public void Clear(bool triggerEvent = true)
    {
        _denseSetCount = 0;
        _lowestDirtyIndex = int.MaxValue;
        for (int i = 0; i < _highestDirtyIndex; i++)
            _sparseSet[i] = -1;
        _highestDirtyIndex = 0;
    }
    
    public void Add(int item1) => Add(item1, default);

    public void Add(int index, int item)
    {
        // grow sparse + entity set if index out of range
        if (_sparseSet.Length <= index)
        {
            var oldSize = _sparseSet.Length;
            var newSize = index + 256;

            // sparse set
            var oldSparse = _sparseSet;
            _sparseSet = ArrayPool<int>.Shared.Rent(newSize);
            Array.Copy(oldSparse, _sparseSet, oldSize);
            for (int i = oldSize; i < _sparseSet.Length; i++)
                _sparseSet[i] = -1;
            ArrayPool<int>.Shared.Return(oldSparse);
        }
        
        var denseIndex = 0;
        if (ContainsUnsafe(index))
            denseIndex = _sparseSet[index];

        // grow dense set if full
        if (_denseSet.Length <= Math.Max(denseIndex,  _denseSetCount))
        {
            var oldDense = _denseSet;
            _denseSet = ArrayPool<int>.Shared.Rent(Math.Min(_denseSet.Length * 2, _sparseSet.Length + 256));
            Array.Copy(oldDense, _denseSet, _denseSetCount);
            ArrayPool<int>.Shared.Return(oldDense);
        }

        if (ContainsUnsafe(index))
        {
            _denseSet[_sparseSet[index]] = item;
            return;
        }

        _sparseSet[index]           = _denseSetCount;
        _denseSet[_denseSetCount++] = item;
        _lowestDirtyIndex = Math.Min(_lowestDirtyIndex, _denseSetCount - 1);
        _highestDirtyIndex = Math.Max(_highestDirtyIndex, _denseSetCount - 1);
    }

    public void Remove(int item1)
    {
        if (!Contains(item1) || _isDisposed)
            return;
        
        var index     = _sparseSet[item1];
        var lastIndex = _denseSetCount - 1;

        var largest = Math.Max(index, lastIndex);
        if (_denseSet.Length <= largest)
        {
            var oldDense = _denseSet;
            _denseSet = ArrayPool<int>.Shared.Rent(Math.Min(_denseSet.Length * 2, _sparseSet.Length + 256));
            Array.Copy(oldDense, _denseSet, _denseSetCount);
            ArrayPool<int>.Shared.Return(oldDense);
        }
        
        _sparseSet[item1] = -1;
        _denseSetCount--;

        if (index == lastIndex)
            return;

        _denseSet[index]                = _denseSet[lastIndex];
        _sparseSet[_denseSet[index]]    = index;
        _lowestDirtyIndex = Math.Min(_lowestDirtyIndex, index);
        _highestDirtyIndex = Math.Max(_highestDirtyIndex, _denseSetCount - 1);
    }

    public void Sort()
    {
        if (_lowestDirtyIndex == int.MaxValue)
            return;

        Array.Sort(_denseSet,  _lowestDirtyIndex, _denseSetCount - _lowestDirtyIndex);

        var count = _lowestDirtyIndex;
        foreach (var item in _denseSet.AsSpan(_lowestDirtyIndex, _denseSetCount - _lowestDirtyIndex))
            _sparseSet[item] = count++;

        _lowestDirtyIndex = int.MaxValue;
    }

    public void Cleanup()
    {
        // shrink dense set
        var oldDense = _denseSet;
        _denseSet = ArrayPool<int>.Shared.Rent(_denseSetCount);
        Array.Copy(oldDense, _denseSet, _denseSetCount);
        ArrayPool<int>.Shared.Return(oldDense);
    }

    public ReadOnlySpan<int> AsSpan => _denseSet.AsSpan(0, _denseSetCount);
    public int[] AsArray => _denseSet;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ContainsUnsafe(int item1)
    {
        return _sparseSet[item1] != -1;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(int item1)
    {
        if (item1 >= _sparseSet.Length)
            return false;
        return _sparseSet[item1] != -1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong ContainsUnsafeInverse01(int item1)
    {
        return _sparseSet[item1] == -1 ? 1LU : 0LU;
    }

    public ref int this[int item1]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref _denseSet[_sparseSet[item1]];
    }

    public int[] DenseSet
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _denseSet;
    }

    public int DenseSetCount
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _denseSetCount;
    }

    public int SparseSetCount
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _sparseSet.Length;
    }

    public void Dispose()
    {
        if (_isDisposed)
            return;
        _isDisposed = true;
        ArrayPool<int>.Shared.Return(_denseSet, true);
        ArrayPool<int>.Shared.Return(_sparseSet, true);
    }
}