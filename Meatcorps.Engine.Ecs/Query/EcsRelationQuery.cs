using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Query;

public class EcsRelationQuery<T1> where T1 : struct 
{
    private readonly EcsWorld _world;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();
    private readonly EcsComponentType _type1;

    public bool Enabled { get; set; } = true;
    
    public EcsRelationQuery(EcsWorld registry)
    {
        _world = registry;
        _type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(_type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(_type1);
        
        _entitySet = _world.Registry.Entities;
    }

    public EcsRelationQuery<T1> WithGateProvider(IEntityProvider provider) 
    {
        if (_providers.Contains(provider))
            return this;
        
        if (provider is not IQueryGateProvider)
            throw new Exception("Only gates are supported for relation queries");
        
        _providers.Add(provider);
        return this;
    }
    
    public void Query(QueryDelegate action)
    {
        if (!Enabled) 
            return;
   
        foreach (var pair in GetPrimary())
            action(ref _entitySet[pair.Entity1], ref _componentSparseSet1[pair.Entity1], ref _entitySet[pair.Entity2],  ref _componentSparseSet1[pair.Entity2]); 
        
        if (_providers.Count > 0)
        {
            foreach (var provider in _providers)
                provider.OnQueryExecuted();
        }
    }
    
    private ReadOnlySpan<RelationPair> GetPrimary()
    {
        if (_providers.Count > 0)
        {
            foreach (var provider in _providers)
            {
                if (provider.GetEntities().Length == 0)
                    return default;
            }
        } 

        return _world.Relations.AllRelationsInGroup(_type1);
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref T1 item1, ref EcsEntity entity2, ref T1 item2); 
}

public static class EcsRelationQueryExtensions
{
    public static EcsRelationQuery<T1> 
        CreateRelationQuery<T1>(this EcsWorld world) 
        where T1 : struct 
    {
        return new EcsRelationQuery<T1>(world);
    }
}