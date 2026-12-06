using System.Runtime.CompilerServices;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Providers;

public class EntityComponentProvider
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<LargeBits> _componentSparseSet;
    
    public ComponentSparseSet<LargeBits> ComponentSparseSet => _componentSparseSet;
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasAll(int entity, LargeBits flags) => _componentSparseSet[entity].HasAll(flags);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasAny(int entity, LargeBits flags) => _componentSparseSet[entity].HasAny(flags);
    
    public EntityComponentProvider(EcsRegistry registry)
    {
        _registry = registry;
        _componentSparseSet = new ComponentSparseSet<LargeBits>(_registry.InitialSize, new EcsComponentType());
        _registry.OnEntityAdded += RegistryOnOnEntityAdded;
        _registry.OnEntityRemoved += RegistryOnOnEntityRemoved;
        _registry.OnComponentAdded += RegistryOnOnComponentAdded;
        _registry.OnComponentRemoved += RegistryOnOnComponentRemoved;
    }

    public bool HasComponent(int entity, EcsComponentType type)
    {
        if (!_componentSparseSet.ContainsUnsafe(entity))
            return false;
        
        return _componentSparseSet[entity].Has(type.Index);
    }

    internal void RegistryOnOnComponentAdded(int arg1, EcsComponentType arg2)
    {
        _componentSparseSet[arg1].Set(arg2.Index);
    }

    private void RegistryOnOnComponentRemoved(int arg1, EcsComponentType arg2)
    {
        if (!_componentSparseSet.ContainsUnsafe(arg1))
            return;
        _componentSparseSet[arg1].Unset(arg2.Index);
    }

    internal void RegistryOnOnEntityAdded(int obj)
    {
        if (_componentSparseSet.ContainsUnsafe(obj))
            return;
        _componentSparseSet.Add(obj, new LargeBits());
    }

    private void RegistryOnOnEntityRemoved(int arg1)
    {
        _componentSparseSet.Remove(arg1);
    }

    public void GetAllComponents<TReturn>(int entity, ref TReturn action) where TReturn : struct, IGetAllFlagsReturnable
    { 
        if (!_componentSparseSet.ContainsUnsafe(entity))
            return;
        _componentSparseSet[entity].GetAllFlags(ref action);
    }

    public void Clear()
    {
        _componentSparseSet.Clear();
    }
}