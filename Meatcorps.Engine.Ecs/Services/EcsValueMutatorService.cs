using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Components.ValueMutator;
using Meatcorps.Engine.Ecs.Data;

namespace Meatcorps.Engine.Ecs.Services;

public sealed class EcsValueMutatorService: IEcsService, IEcsPreUpdate, IDisposable
{
    private readonly EcsTreeService _treeService;
    private readonly EcsComponentType _ownerComponentType;
    private readonly ComponentSparseSet<ValueMutatorComponent> _valueMutatorSparseSet;
    private readonly EntityList _removeMutator;
    private readonly SparseSet _dirtyGroups = new SparseSet(256);
    private readonly SparseSet _entityBelongToGroup = new SparseSet(256);
    private readonly Dictionary<int, ValueMutatorCollection> _mutators = new(64);
    private bool _disposed;

    public EcsValueMutatorService(EcsWorld world)
    {
        _treeService = world.TreeService;
        _removeMutator = new EntityList(world, 256);
        var mutatorType = EcsComponentRegistry.GetOrRegisterComponentType<ValueMutatorComponent>();
        world.Registry.Register(mutatorType);
        world.Registry.Get(mutatorType).OnComponentAdded += OnComponentAdded;
        _ownerComponentType = EcsComponentRegistry.GetOrRegisterComponentType<ValueMutatorOwner>();
        _valueMutatorSparseSet = world.Registry.Get<ValueMutatorComponent>(mutatorType);
        _treeService.TreeChildAdded += OnTreeChildAdded;
        world.Registry.Register(mutatorType);
        world.Registry.Get(mutatorType).OnComponentRemoved += OnComponentRemoved;
    }

    private void OnComponentRemoved(int id, EcsComponentType _)
    {
        MarkForRemoval(id);
    }

    private void OnTreeChildAdded(int id)
    {
        if (!_valueMutatorSparseSet.ContainsUnsafe(id))
            return;
        
        OnComponentAdded(id, _ownerComponentType); // We don't really use the component type xD
    }

    private void OnComponentAdded(int id, EcsComponentType _)
    {
        var groupId = _treeService.GetParentWithComponent(id, _ownerComponentType);
        if (groupId == 0)
            return;
        
        if (!_mutators.TryGetValue(groupId, out var mutators))
            mutators = _mutators[groupId] = new ValueMutatorCollection();
        
        mutators.Add(id, _valueMutatorSparseSet[id]);
        _entityBelongToGroup.Add(id, groupId);
    }

    public float GetValue(float value, EcsEntity entity, long mask)
    {
        if (!_mutators.TryGetValue(entity.Id, out var mutators))
            return value;
        
        mutators.GetValue(ref value, mask);
        return value;
    }
    
    internal void MarkForRemoval(int id)
    {
        if (!_entityBelongToGroup.ContainsUnsafe(id))
            return;
        _removeMutator.AddUnsafe(id);
        
        var groupId = _entityBelongToGroup[id];
        if (_mutators.ContainsKey(groupId))
            _dirtyGroups.Add(groupId, groupId);
        
        _entityBelongToGroup.Remove(id);
    }

    public void PreUpdate(float deltaTime)
    {
        if (_dirtyGroups.DenseSetCount == 0)
            return;

        foreach (var group in _dirtyGroups.AsSpan)
            _mutators[group].RemoveAll(_removeMutator);
        
        _dirtyGroups.Clear();
        _removeMutator.Clear();
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        
        _disposed = true;
        _removeMutator.Dispose();
        _dirtyGroups.Dispose();
        _entityBelongToGroup.Dispose();
        
        if (_mutators.Count == 0)
            return;
        
        foreach (var mutators in _mutators.Values)
            mutators.Dispose();
        
        _mutators.Clear();
    }
}

public class ValueMutatorCollection: IDisposable
{
    public FastUnorderedList<(int, ValueMutatorComponent)> Flat { get; } = new FastUnorderedList<(int, ValueMutatorComponent)>(32, true);
    public FastUnorderedList<(int, ValueMutatorComponent)> Multi { get; } = new FastUnorderedList<(int, ValueMutatorComponent)>(32, true);
    public FastUnorderedList<(int, ValueMutatorComponent)> Cap { get; } = new FastUnorderedList<(int, ValueMutatorComponent)>(32, true);
    public FastUnorderedList<(int, ValueMutatorComponent)> Override { get; } = new FastUnorderedList<(int, ValueMutatorComponent)>(32, true);
    
    public void Add(int entity, in ValueMutatorComponent component)
    {
        switch (component.Type)
        {
            case ValueMutatorType.Flat:
                Flat.Add((entity, component));
                break;
            case ValueMutatorType.Multiplicative:
                Multi.Add((entity, component));
                break;
            case ValueMutatorType.HardCap:
                Cap.Add((entity, component));
                break;
            case ValueMutatorType.Override:
                Override.Add((entity, component));
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
    
    public void GetValue(ref float value, long mask)
    {
        foreach (var mutate in Override.AsSpan)
        {
            if ((mutate.Item2.Mask & mask) == 0) 
                continue;
            
            value = mutate.Item2.Value;
            return;
        }

        foreach (var mutate in Flat.AsSpan)
        {
            if ((mutate.Item2.Mask & mask) == 0) 
                continue;
            
            value += mutate.Item2.Value;
        }

        foreach (var mutate in Multi.AsSpan)
        {
            if ((mutate.Item2.Mask & mask) == 0) 
                continue;
            
            value *= mutate.Item2.Value;
        }
        
        foreach (var mutate in Cap.AsSpan)
        {
            if ((mutate.Item2.Mask & mask) == 0) 
                continue;
            
            value = mutate.Item2.Min 
                ? MathF.Max(value, mutate.Item2.Value) 
                : MathF.Min(value, mutate.Item2.Value);
        }
        
    }
    
    public void RemoveAll(EntityList removeList)
    {
        if (removeList.DenseSetCount == 0)
            return;
        
        for (var i = 0; i < Flat.Count; i++)
        {
            if (removeList.Contains(Flat[i].Item1))
            {
                Flat.RemoveAtUnSafe(i);
                i--;
            }
        }
        for (var i = 0; i < Multi.Count; i++)
        {
            if (!removeList.Contains(Multi[i].Item1)) 
                continue;
            Multi.RemoveAtUnSafe(i);
            i--;
        }
        for (var i = 0; i < Cap.Count; i++)
        {
            if (!removeList.Contains(Cap[i].Item1)) 
                continue;
            Cap.RemoveAtUnSafe(i);
            i--;
        }
        for (var i = 0; i < Override.Count; i++)
        {
            if (!removeList.Contains(Override[i].Item1)) 
                continue;
            Override.RemoveAtUnSafe(i);
            i--;
        }
    } 
    
    public void Dispose()
    {
        Flat.Dispose();
        Multi.Dispose();
        Cap.Dispose();
        Override.Dispose();
    }
}