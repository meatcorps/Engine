using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data;

public class ComponentSparseSet<T> : IComponentSparseSet, IComponentSparseSetInternal, IDisposable where T : struct
{
    public EcsComponentType Type { get; }
    private DenseSetItem[] _denseSet;
    private int _denseSetCount;
    private int[] _sparseSet;
    private int[] _entitySet;
    private int _lowestDirtyIndex = int.MaxValue;
    private bool _isDisposed;
    
    public event Action<int, EcsComponentType>? OnComponentAdded;
    public event Action<int, EcsComponentType>? OnComponentRemoved;

    public ComponentSparseSet(int capacity, EcsComponentType type)
    {
        Type = type;
        _denseSet   = ArrayPool<DenseSetItem>.Shared.Rent(256);
        _sparseSet  = ArrayPool<int>.Shared.Rent(capacity);
        _entitySet  = ArrayPool<int>.Shared.Rent(256);
        for (int i = 0; i < _sparseSet.Length; i++)
            _sparseSet[i] = -1;
    }

    public void Clear(bool triggerEvent = true)
    {
        if (triggerEvent)
            foreach (var entity in EntitySet)
                OnComponentRemoved?.Invoke(entity, Type);
        
        _denseSetCount = 0;
        for (var i = 0; i < _sparseSet.Length; i++)
        {
            _sparseSet[i] = -1;
        }
    }
    
    public void Add(int item1) => Add(item1, default);

    public void Add(int index, T item, bool triggerEvent = true)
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
            _denseSet = ArrayPool<DenseSetItem>.Shared.Rent(Math.Min((_denseSet.Length + 1) * 2, _sparseSet.Length + 256));
            Array.Copy(oldDense, _denseSet, _denseSetCount);
            ArrayPool<DenseSetItem>.Shared.Return(oldDense);
        }

        // grow entity set to match dense set if needed (same policy as dense set)
        if (_entitySet.Length <= Math.Max(denseIndex,  _denseSetCount))
        {
            var oldEntity = _entitySet;
            _entitySet = ArrayPool<int>.Shared.Rent(Math.Min((_entitySet.Length + 1) * 2, _sparseSet.Length + 256));
            Array.Copy(oldEntity, _entitySet, _denseSetCount);
            ArrayPool<int>.Shared.Return(oldEntity);
        }
        
            
        if (ContainsUnsafe(index))
        {   
            _denseSet[_sparseSet[index]] = new DenseSetItem(index, item);
            _entitySet[_sparseSet[index]] = index;
            OnComponentAdded?.Invoke(index, Type);
            return;
        }
        
        _sparseSet[index]           = _denseSetCount;
        _entitySet[_denseSetCount] = index;

        _denseSet[_denseSetCount++] = new DenseSetItem(index, item);
        _lowestDirtyIndex = Math.Min(_lowestDirtyIndex, _denseSetCount - 1);
        
        if (triggerEvent)
            OnComponentAdded?.Invoke(index, Type);
    }

    public void Remove(int item1)
    {
        if (item1 < 0 || item1 >= _sparseSet.Length || _isDisposed)
            return;
        
        var index     = _sparseSet[item1];
        
        if (index == -1)
            return;
        
        OnComponentRemoved?.Invoke(item1, Type);
        
        var lastIndex = _denseSetCount - 1;

        _sparseSet[item1] = -1;
        _denseSetCount--;

        if (index == lastIndex)
            return;

        _denseSet[index]                      = _denseSet[lastIndex];
        _sparseSet[_denseSet[index].Index]    = index;
        _entitySet[index]                     = _denseSet[index].Index;
        _lowestDirtyIndex = Math.Min(_lowestDirtyIndex, index);
    }

    public void Sort()
    {
        if (_lowestDirtyIndex == int.MaxValue)
            return;

        Array.Sort(_denseSet,  _lowestDirtyIndex, _denseSetCount - _lowestDirtyIndex);
        Array.Sort(_entitySet, _lowestDirtyIndex, _denseSetCount - _lowestDirtyIndex);

        var count = _lowestDirtyIndex;
        foreach (var item in _denseSet.AsSpan(_lowestDirtyIndex, _denseSetCount - _lowestDirtyIndex))
            _sparseSet[item.Index] = count++;

        _lowestDirtyIndex = int.MaxValue;
    }

    public void Cleanup()
    {
        // shrink dense set
        var oldDense = _denseSet;
        _denseSet = ArrayPool<DenseSetItem>.Shared.Rent(_denseSetCount);
        Array.Copy(oldDense, _denseSet, _denseSetCount);
        ArrayPool<DenseSetItem>.Shared.Return(oldDense);

        // shrink entity set to match dense set
        var oldEntity = _entitySet;
        _entitySet = ArrayPool<int>.Shared.Rent(_denseSetCount);
        Array.Copy(oldEntity, _entitySet, _denseSetCount);
        ArrayPool<int>.Shared.Return(oldEntity);
    }

    public ReadOnlySpan<int> EntitySet => _entitySet.AsSpan(0, _denseSetCount);
    public int[] EntitySetArray => _entitySet;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ContainsUnsafe(int item1)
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

    public void CopyTo(int entityFrom, int entityTo, EcsRegistry registry, bool triggerEvent = true)
    {
        var targetSparseSet = registry.Register<T>(Type);
        targetSparseSet.Add(entityTo, this[entityFrom], triggerEvent);
    }

    public void CopyTo(int entityFrom, int entityTo, bool triggerEvent = true)
    {
        Add(entityTo, this[entityFrom], triggerEvent);
    }

    public object GetComponent(int entity)
    {
        return this[entity];
    }

    public void SetComponent(int entity, object component)
    {
        if (ContainsUnsafe(entity))
            return;
        
        Add(entity, (T)component, false);
    }

    public void TriggerOnComponentAdded(int entity)
    {
        OnComponentAdded?.Invoke(entity, Type);
    }

    public void TriggerOnComponentRemoved(int entity)
    {
        OnComponentRemoved?.Invoke(entity, Type);
    }

    public ref T this[int item1]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref _denseSet[_sparseSet[item1]].Item;
    }

    public DenseSetItem[] DenseSet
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
        ArrayPool<DenseSetItem>.Shared.Return(_denseSet, true);
        ArrayPool<int>.Shared.Return(_sparseSet, true);
        ArrayPool<int>.Shared.Return(_entitySet, true);
        OnComponentAdded = null;
        OnComponentRemoved = null;
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }

    public struct DenseSetItem : IComparable<DenseSetItem>
    {
        public int Index;
        public T   Item;

        public DenseSetItem(int index, T item)
        {
            Index = index;
            Item  = item;
        }

        public int CompareTo(DenseSetItem other)
        {
            return Index.CompareTo(other.Index);
        }
    }

    public string DebugString()
    {
        var sb = new StringBuilder();
        sb.AppendLine(
            $"SparseSet<{typeof(T).Name}> (Count: {_denseSet.Length}/{_denseSetCount}) (SparseSetCount: {_sparseSet.Length})");
        sb.AppendLine("DenseSet:");
        for (int i = 0; i < _denseSetCount; i++)
            sb.AppendLine($" {i}: {_denseSet[i].Item}({_denseSet[i].Index})");

        sb.AppendLine("SparseSet:");
        for (int i = 0; i < _sparseSet.Length; i++)
            sb.AppendLine($"  {i}: ({_sparseSet[i]})");

        return sb.ToString();
    }
}

public interface ISparseSet
{
    void Add(int entityId);
    bool ContainsUnsafe(int entityId);
    int  DenseSetCount  { get; }
    int  SparseSetCount { get; }
    void Sort();
    void Cleanup();
    void Clear(bool triggerEvent = true);
    void Remove(int item1);
}

public interface IComponentSparseSet : ISparseSet
{
    EcsComponentType Type { get; }
    ReadOnlySpan<int> EntitySet { get; }
    event Action<int, EcsComponentType>? OnComponentAdded;
    event Action<int, EcsComponentType>? OnComponentRemoved;
    void CopyTo(int entityFrom, int entityTo, EcsRegistry registry, bool triggerEvent = true);
    void CopyTo(int entityFrom, int entityTo, bool triggerEvent = true);
}

internal interface IComponentSparseSetInternal
{
    object GetComponent(int entity);
    void SetComponent(int entity, object component);
    
    void TriggerOnComponentAdded(int entity);
    void TriggerOnComponentRemoved(int entity);
}

public struct SparseSetEnumerator<T> where T : struct
{
    private readonly ComponentSparseSet<T> _target;
    private int _index;

    public SparseSetEnumerator(ComponentSparseSet<T> target)
    {
        _target = target;
        _index  = -1;
    }

    public int Current => _target.DenseSet[_index].Index;

    public bool MoveNext()
    {
        _index++;
        return _index < _target.DenseSetCount;
    }
}