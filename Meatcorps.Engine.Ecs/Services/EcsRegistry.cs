using System.Runtime.CompilerServices;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Providers;
using Meatcorps.Engine.Ecs.Providers.Query;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsRegistry: IDisposable
{
    private IComponentSparseSet?[] _sparseSets = new IComponentSparseSet[64];
    public int InitialSize = 1000;
    private bool _cleanupNeeded = false;
    private bool _sortNeeded = false;
    private FastUnorderedList<int> _freeIds;
    private int _nextEntityId = 1;
    public EntityComponentProvider EntityComponents;

    public ComponentSparseSet<EcsEntity> Entities { get; }
    public event Action<int>? OnEntityAdded;
    public event Action<int>? OnEntityRemoved;
    public event Action<int, EcsComponentType>? OnComponentAdded;
    public event Action<int, EcsComponentType>? OnComponentRemoved;

    public ReadOnlySpan<ISparseSet?> SparseSets => _sparseSets;
    
    public ComponentCollectionManager ComponentCollectionManager { get; private set; }
    
    public EcsRegistry(int initialSize = 100000)
    {
        InitialSize = initialSize;
        Entities = new ComponentSparseSet<EcsEntity>(initialSize, new EcsComponentType());
        _freeIds = new FastUnorderedList<int>(initialSize, true);
        _removeFromSparseSet = new RemoveFromSparseSet(_sparseSets, this);
        EntityComponents = new EntityComponentProvider(this);
        ComponentCollectionManager = new ComponentCollectionManager(this);
        
        foreach (var component in EcsComponentRegistry.GetComponents())
            Register(component);
    }

    public void AddEntity(ref EcsEntity entity)
    {
        if (_freeIds.Count > 0)
        {
            entity.Id = _freeIds[0];
            _freeIds.RemoveAt(0);
        } else
            entity.Id = _nextEntityId++;
        
        Entities.Add(entity.Id, entity);
        _sortNeeded = true;
        OnEntityAdded?.Invoke(entity.Id);
    }

    internal void AddEntityNoEvents(ref EcsEntity entity)
    {
        if (_freeIds.Count > 0)
        {
            entity.Id = _freeIds[0];
            _freeIds.RemoveAt(0);
        } else
            entity.Id = _nextEntityId++;
        
        Entities.Add(entity.Id, entity);
        _sortNeeded = true;
    }
    
    // For deserialization
    internal void AddEntityUnsafe(in EcsEntity entity)
    {
        Entities.Add(entity.Id, entity);
        _sortNeeded = true;
        _nextEntityId = Math.Max(_nextEntityId, entity.Id + 1);
    }

    internal void TriggerEntityAdded(int entity)
    {
        OnEntityAdded?.Invoke(entity);
    }

    internal void TriggerComponentAdded(int entity, EcsComponentType type)
    {
        OnComponentAdded?.Invoke(entity, type);
    }
    
    internal void TriggerComponentRemoved(int entity, EcsComponentType type)
    {
        OnComponentRemoved?.Invoke(entity, type);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IComponentSparseSet Get(EcsComponentType type)
        => _sparseSets[type.Index]!;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ComponentSparseSet<T> Get<T>(EcsComponentType type) where T : struct
        => (ComponentSparseSet<T>)_sparseSets[type.Index]!;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Has(int entity, EcsComponentType type)
    {
        return EntityComponents.HasComponent(entity, type);
    }
    
    public void Register(int entity, EcsComponentType type) 
    {
        if (!Entities.ContainsUnsafe(entity))
            return;
        
        Get(type).Add(entity);
        _sortNeeded = true;
        
        EntityComponents.ComponentSparseSet[entity].Set(type.Index);
        Get(type).Add(entity);
        OnComponentAdded?.Invoke(entity, type);
    }

    public ComponentSparseSet<T> Register<T>(EcsComponentType type) where T : struct
    {
        if (type.Type != typeof(T))
            throw new ArgumentException($"Type mismatch: {type.Type} != {typeof(T)}");
        
        if (type.Index >= _sparseSets.Length)
            Array.Resize(ref _sparseSets, type.Index + 64);
        
        if (_sparseSets[type.Index] != null)
            return Get<T>(type);
        
        var instance = new ComponentSparseSet<T>(InitialSize, type);
        _sparseSets[type.Index] = instance;
        return instance;       
    }

    internal void Register(EcsComponentType type)
    {
        if (type.Index >= _sparseSets.Length)
            Array.Resize(ref _sparseSets, type.Index + 64);
        
        if (_sparseSets[type.Index] != null)
            return;
        
        var sparseSetType = typeof(ComponentSparseSet<>).MakeGenericType(type.Type);
        var sparseSet = (IComponentSparseSet)Activator.CreateInstance(sparseSetType, InitialSize, type)!;
        _sparseSets[type.Index] = sparseSet;
    }
    
    public void Register<T>(int entity, EcsComponentType type, T component) where T : struct
    {
        if (type.Index >= _sparseSets.Length)
            Array.Resize(ref _sparseSets, type.Index + 64);
        
        if (!Entities.ContainsUnsafe(entity))
            return;
        
        if (_sparseSets[type.Index] == null)
            Register<T>(type);       
        
        EntityComponents.ComponentSparseSet[entity].Set(type.Index);
        Get<T>(type).Add(entity, component);
        OnComponentAdded?.Invoke(entity, type);
        _sortNeeded = true;
    }
    
    public void RegisterUnsafe<T>(int entity, EcsComponentType type, T component) where T : struct
    {
        if (!Entities.ContainsUnsafe(entity))
            return;
        
        EntityComponents.ComponentSparseSet[entity].Set(type.Index);
        Get<T>(type).Add(entity, component);
        OnComponentAdded?.Invoke(entity, type);
        _sortNeeded = true;
    }

    public void Remove(int entity, EcsComponentType type)
    {
        if (!Entities.ContainsUnsafe(entity))
            return;
        var sparseSet = _sparseSets[type.Index];
        
        if (sparseSet == null || !sparseSet.ContainsUnsafe(entity))
            return;
        
        OnComponentRemoved?.Invoke(entity, type);
        _sparseSets[type.Index]!.Remove(entity);
        
        _cleanupNeeded = true;
        _sortNeeded = true;
    }

    public void Remove(int entity)
    {
        if (!Entities.ContainsUnsafe(entity))
            return;
        
        _removeFromSparseSet.Entity = entity;
        _removeFromSparseSet.SparseSet = _sparseSets;

        EntityComponents.GetAllComponents(entity, ref _removeFromSparseSet);
        OnEntityRemoved?.Invoke(entity);
        
        Entities[entity].Id = 0;
        Entities.Remove(entity);
        
        _cleanupNeeded = true;
        _sortNeeded = true;
        _freeIds.Add(entity);
    }
    
    private RemoveFromSparseSet _removeFromSparseSet;
    
    private struct RemoveFromSparseSet: IGetAllFlagsReturnable
    {
        public int Entity;
        public IComponentSparseSet?[] SparseSet;
        private readonly EcsRegistry _registry;

        public RemoveFromSparseSet(IComponentSparseSet?[] sparseSets, EcsRegistry registry)
        {
            SparseSet = sparseSets;
            _registry = registry;
        }
        
        public void NextFlag(int componentIndex)
        {
            SparseSet[componentIndex]!.Remove(Entity);
            _registry.TriggerComponentRemoved(Entity, EcsComponentRegistry.GetComponentUnsafe(componentIndex));
        }
    }
    
    public void RemoveUnsafe(int entity, EcsComponentType type)
    {
        _sparseSets[type.Index]!.Remove(entity);
        OnComponentRemoved?.Invoke(entity, type);
        
        _cleanupNeeded = true;
        _sortNeeded = true;
    }
    
    public void Cleanup()
    {
        if (!_cleanupNeeded)
            return;
        
        Entities.Cleanup();
        foreach (var sparseSet in _sparseSets)
        {
            sparseSet?.Cleanup();
        }
        
        _cleanupNeeded = false;
    }

    public void Sort()
    {
        if (!_sortNeeded)
            return;
        
        Entities.Sort();
        foreach (var sparseSet in _sparseSets)
        {
            sparseSet?.Sort();
        }
        _sortNeeded = false;
    }

    public void Clear()
    {
        foreach (var entity in Entities.EntitySet)
            OnEntityRemoved?.Invoke(entity);
        
        foreach (var sparseSet in _sparseSets)
        {
            if (sparseSet == null)
                continue;

            var sparseSetInternal = (IComponentSparseSetInternal)sparseSet;
            
            foreach (var entity in sparseSet.EntitySet)
            {
                OnComponentRemoved?.Invoke(entity, sparseSet.Type); 
                sparseSetInternal.TriggerOnComponentRemoved(entity);
            }
        }

        foreach (var sparseSet in _sparseSets)
            sparseSet?.Clear(false);
        
        Entities.Clear();
        EntityComponents.Clear();
        _cleanupNeeded = true;
        _sortNeeded = false;     
        _freeIds.Clear();         
        _nextEntityId = 1;        
        ComponentCollectionManager.Clear();
    }
    
    public void Dispose()
    {
        foreach (var sparseSet in _sparseSets)
        {
            if (sparseSet == null)
                continue;
            ((IDisposable)sparseSet).Dispose();
        }
        
        ComponentCollectionManager.Dispose();
        _freeIds.Dispose();
        Entities.Dispose();
    }
}