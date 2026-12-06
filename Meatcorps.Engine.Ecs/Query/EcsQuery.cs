using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Providers;
using Meatcorps.Engine.Ecs.Providers.Query;
using Meatcorps.Engine.Ecs.Services;
using Meatcorps.Engine.Jobs.Data;

namespace Meatcorps.Engine.Ecs.Query;

internal class EcsQuery_TEMPLATE<T1> where T1 : struct 
{
    private readonly EcsWorld _world;
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    
    public EcsQuery_TEMPLATE(EcsWorld world)
    {
        _world = world;
        _registry = world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        
        _entitySet = _registry.Entities;
    }

    public EcsQuery_TEMPLATE<T1> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery_TEMPLATE<T1> WithProvider(IEntityProvider provider) 
    {
        if (_providers.Contains(provider))
            return this;
        
        _providers.Add(provider);
        return this;
    }
    
    public void Query(QueryDelegate action)
    {
        if (!Enabled) 
            return;
   
        foreach (var index in GetPrimary())
            action(ref _entitySet[index],  ref _componentSparseSet1[index]); 
        
        if (_providers.Count > 0)
        {
            foreach (var provider in _providers)
                provider.OnQueryExecuted();
        }
    }
    
    public void ParallelQuery(QueryDelegate action, int maxBatchSize = 1024)
    {
        if (_world.JobScheduler is null)
            throw new InvalidOperationException("Setup the jobScheduler first!");
        
        if (!Enabled) 
            return;

        var data = GetPrimaryArray();
        
        _world.JobScheduler.ScheduleForEach(Job, 0, data.Item2, maxBatchSize);

        void Job(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                action(ref _entitySet[index],  ref _componentSparseSet1[index]); 
                
            }
        }
        
        if (_providers.Count > 0)
        {
            foreach (var provider in _providers)
                provider.OnQueryExecuted();
        }
    }
    
    private ReadOnlySpan<int> GetPrimary()
    {
        if (_providers.Count > 0)
        {
            ReadOnlySpan<int> span = default;
            foreach (var provider in _providers)
                span = provider.GetEntities(span);
            
            return span;
        } 

        return _componentSparseSet1.EntitySet;
    }
    
    private (int[], int) GetPrimaryArray()
    {
        if (_providers.Count > 0)
        {
            var span = (Array.Empty<int>(), 0);
            foreach (var provider in _providers)
                span = provider.GetEntitiesAsArray(span);
            
            return span;
        } 

        return (_componentSparseSet1.EntitySetArray, _componentSparseSet1.DenseSetCount);
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1); 
}

//START REPEAT=2-8
//START_FROM:1
internal class EcsQuery_TEMPLATE<T1,T2> where T1 : struct where T2 : struct //CHANGEINLINE: T1,T2<>T_X_<>,|||where T1 : struct where T2 : struct<>where T_X_ : struct <> 
{
    private readonly EcsRegistry _registry;
    //REPEAT_BLOCK: T1<>T_X_|||_componentSparseSet1<>_componentSparseSet_X_
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    //END_REPEAT_BLOCK
    private readonly ComponentSparseSet<T2> _componentSparseSet2; //DISCARD
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery_TEMPLATE(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        //REPEAT_BLOCK: 1<>_X_
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        //END_REPEAT_BLOCK
        
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>(); //DISCARD
        _world.Registry.Register<T2>(type2); //DISCARD
        _componentSparseSet2 = _world.Registry.Get<T2>(type2); //DISCARD
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery_TEMPLATE<T1,T2> WithFilter(ComponentsSignature signature) //CHANGEINLINE: T1,T2<>T_X_<>,
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery_TEMPLATE<T1,T2> WithProvider(IEntityProvider provider) //CHANGEINLINE: T1,T2<>T_X_<>,
    {
        if (_providers.Contains(provider))
            return this;
        
        if (provider is ComponentCollectionProvider)
            _containsComponentCollectionProvider = true;
        
        _providers.Add(provider);
        return this;
    }
    
    public void Query(QueryDelegate action)
    {
        if (!Enabled) 
            return;
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                action(ref _entitySet[index], ref _componentSparseSet1[index], ref _componentSparseSet2[index]); //CHANGEINLINE: ref _componentSparseSet1[index], ref _componentSparseSet2[index]<> ref _componentSparseSet_X_[index]<>,
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if (!_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index)) //CHANGEINLINE: !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index)<> !_componentSparseSet_X_.ContainsUnsafe(index) <>||
                    continue;
                action(ref _entitySet[index], ref _componentSparseSet1[index], ref _componentSparseSet2[index]); //CHANGEINLINE: ref _componentSparseSet1[index], ref _componentSparseSet2[index]<> ref _componentSparseSet_X_[index]<>,
            }
        }
        
        if (_providers.Count > 0)
        {
            foreach (var provider in _providers)
                provider.OnQueryExecuted();
        }
    }
    
    
    
    public void ParallelQuery(QueryDelegate action, int maxBatchSize = 1024)
    {
        if (_world.JobScheduler is null)
            throw new InvalidOperationException("Setup the jobScheduler first!");
        
        if (!Enabled) 
            return;

        var data = GetPrimaryArray();
        
        if (_containsComponentCollectionProvider)
        {
            _world.JobScheduler.ScheduleForEach(Job1, 0, data.Item2, maxBatchSize);
        }
        else
        {
            _world.JobScheduler.ScheduleForEach(Job2, 0, data.Item2, maxBatchSize);
        }
        
        void Job1(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                var index = data.Item1[i];
                action(ref _entitySet[index], ref _componentSparseSet1[index], ref _componentSparseSet2[index]); //CHANGEINLINE: ref _componentSparseSet1[index], ref _componentSparseSet2[index]<> ref _componentSparseSet_X_[index]<>,
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if (!_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index)) //CHANGEINLINE: !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index)<> !_componentSparseSet_X_.ContainsUnsafe(index) <>||
                    continue;
                action(ref _entitySet[index], ref _componentSparseSet1[index], ref _componentSparseSet2[index]); //CHANGEINLINE: ref _componentSparseSet1[index], ref _componentSparseSet2[index]<> ref _componentSparseSet_X_[index]<>,
            }
        }
        
        if (_providers.Count > 0)
        {
            foreach (var provider in _providers)
                provider.OnQueryExecuted();
        }
    }
    
    private ReadOnlySpan<int> GetPrimary()
    {
        if (_providers.Count > 0)
        {
            ReadOnlySpan<int> span = default;
            foreach (var provider in _providers)
                span = provider.GetEntities(span);
            
            return span;
        } 

        var primary = _componentSparseSet1.EntitySet;
        //START_FROM:2
        //REPEAT_BLOCK: 2<>_X_
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
        //END_REPEAT_BLOCK
        return primary;
    }
    
    private (int[], int) GetPrimaryArray()
    {
        if (_providers.Count > 0)
        {
            var span = (Array.Empty<int>(), 0);
            foreach (var provider in _providers)
                span = provider.GetEntitiesAsArray(span);
            
            return span;
        } 

        var primary = (_componentSparseSet1.EntitySetArray, _componentSparseSet1.DenseSetCount);
        //START_FROM:2
        //REPEAT_BLOCK: Set2<>Set_X_
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        //END_REPEAT_BLOCK
        return primary;
    }
    
    //START_FROM:1
    public delegate void QueryDelegate(ref EcsEntity entity, ref T1 item1, ref T2 item2); //CHANGEINLINE: ref T1 item1, ref T2 item2<> ref T_X_ item_X_<>,
}
//END REPEAT