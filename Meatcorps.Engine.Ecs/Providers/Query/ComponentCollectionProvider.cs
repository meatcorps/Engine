using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Providers.Query;

public class ComponentCollectionProvider: IEntityProvider, IDisposable
{
    private readonly EcsRegistry _registry;
    private readonly ComponentsSignature _signature;
    private SparseSet _entities;
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;

    public ComponentCollectionProvider(EcsRegistry registry, ComponentsSignature signature)
    {
        _registry = registry;
        _signature = signature;
        _entities = new SparseSet(_registry.InitialSize);
        _largeBitsSet = registry.EntityComponents.ComponentSparseSet;

        foreach (var includeType in signature.Inclusions)
        {
            _registry.Register(includeType);
            var sparseSet = _registry.Get(includeType);
            sparseSet.OnComponentAdded += SparseSetOnOnComponentAdded;
            sparseSet.OnComponentRemoved += SparseSetOnOnComponentRemoved;
        }

        foreach (var exclusionType in signature.Exclusions)
        {
            _registry.Register(exclusionType);
            var sparseSet = _registry.Get(exclusionType);
            sparseSet.OnComponentAdded += SparseSetOnOnComponentRemoved;
            sparseSet.OnComponentRemoved += SparseSetOnOnComponentAdded;
        }
        
        AnalyzeCurrent();
    }

    private void AnalyzeCurrent()
    {
        var primary = GetPrimary();
        
        foreach (var entity in primary)
        {   
            ref var bitSet = ref _largeBitsSet[entity];

            if (!bitSet.HasAll(_signature.IncludedBits) || bitSet.HasAny(_signature.ExcludedBits))
            {
                if (_entities.Contains(entity))
                    _entities.Remove(entity);
                continue;
            }

            _entities.Add(entity, entity);
        }
    }
    
    private ReadOnlySpan<int> GetPrimary()
    {
        var _minSet = int.MaxValue;

        ReadOnlySpan<int> primary = default;
        
        foreach (var componentType in _signature.Inclusions)
        {
            var sparseSet = _registry.Get(componentType);
            if (sparseSet.DenseSetCount < _minSet)
            {
                primary = sparseSet.EntitySet;
                _minSet = sparseSet.DenseSetCount;
            }
        }
        return primary;
    }

    private void SparseSetOnOnComponentRemoved(int entity, EcsComponentType _)
    {
        _entities.Remove(entity);
    }

    private void SparseSetOnOnComponentAdded(int entity, EcsComponentType _)
    {
        if (_entities.Contains(entity) || !_largeBitsSet.ContainsUnsafe(entity))
            return;
        
        ref var bitSet = ref _largeBitsSet[entity];
        if (!bitSet.HasAll(_signature.IncludedBits) || bitSet.HasAny(_signature.ExcludedBits))
            return;
        
        _entities.Add(entity, entity);
    }

    public ReadOnlySpan<int> GetEntities(ReadOnlySpan<int> span = default)
    {
        return _entities.AsSpan;
    }

    public (int[], int) GetEntitiesAsArray((int[], int) array)
    {
        return (_entities.AsArray, _entities.DenseSetCount);
    }

    public void OnQueryExecuted()
    {
        
    }
    
    public void Clear()
    {
        _entities.Clear();
        _largeBitsSet.Clear();
    }

    public void Dispose()
    {
        foreach (var includeType in _signature.Inclusions)
        {
            var sparseSet = _registry.Get(includeType);
            sparseSet.OnComponentAdded -= SparseSetOnOnComponentAdded;
            sparseSet.OnComponentRemoved -= SparseSetOnOnComponentRemoved;
        }

        foreach (var exclusionType in _signature.Exclusions)
        {
            var sparseSet = _registry.Get(exclusionType);
            sparseSet.OnComponentAdded -= SparseSetOnOnComponentRemoved;
            sparseSet.OnComponentRemoved -= SparseSetOnOnComponentAdded;
        }
        
        _entities.Dispose();
    }
}