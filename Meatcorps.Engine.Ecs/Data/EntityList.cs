using System.Buffers;
using System.Runtime.CompilerServices;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data;

public class EntityList: IDisposable
{
    private readonly EcsWorld _world;
    private int[] _denseSet;
    private int _denseSetCount;
    private int[] _sparseSet;
    private bool _isDisposed;

    public EntityList(EcsWorld world, int capacity)
    {
        _world = world;
        _denseSet   = ArrayPool<int>.Shared.Rent(capacity);
        _sparseSet  = ArrayPool<int>.Shared.Rent(capacity);
        for (int i = 0; i < _sparseSet.Length; i++)
            _sparseSet[i] = -1;
        
        _world.Registry.OnEntityAdded += RegistryOnOnEntityAdded;
    }

    private void RegistryOnOnEntityAdded(int obj)
    {
        EnsureCapacity(obj);
    }

    public void Clear()
    {
        for (var i = 0; i < _denseSetCount; i++)
            _sparseSet[_denseSet[i]] = -1;
        _denseSetCount = 0;
    }

    public void AddUnsafe(int index)
    {
        if (ContainsUnsafe(index))
            return;

        _sparseSet[index]           = _denseSetCount;
        _denseSet[_denseSetCount++] = index;
    }

    public void EnsureCapacity(int capacity)
    {
        if (_sparseSet.Length <= capacity)
        {
            var oldSize = _sparseSet.Length;
            var newSize = capacity + 256;

            // sparse set
            var oldSparse = _sparseSet;
            _sparseSet = ArrayPool<int>.Shared.Rent(newSize);
            Array.Copy(oldSparse, _sparseSet, oldSize);
            for (int i = oldSize; i < _sparseSet.Length; i++)
                _sparseSet[i] = -1;
            ArrayPool<int>.Shared.Return(oldSparse);
        }

        // grow dense set if full
        if (_denseSet.Length <= capacity)
        {
            var oldDense = _denseSet;
            _denseSet = ArrayPool<int>.Shared.Rent(capacity);
            Array.Copy(oldDense, _denseSet, _denseSetCount);
            ArrayPool<int>.Shared.Return(oldDense);
        }
    }

    public void Remove(int item1)
    {
        if (!ContainsUnsafe(item1) || _isDisposed)
            return;
        
        var index     = _sparseSet[item1];
        var lastIndex = _denseSetCount - 1;

        _sparseSet[item1] = -1;
        _denseSetCount--;

        if (index == lastIndex)
            return;

        _denseSet[index]                      = _denseSet[lastIndex];
        _sparseSet[_denseSet[index]]    = index;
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
        _world.Registry.OnEntityAdded -= RegistryOnOnEntityAdded;
    }
}