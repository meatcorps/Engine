//GENERATED CODE, DO NOT EDIT use CodeGenerator.cs!

using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Providers;
using Meatcorps.Engine.Ecs.Providers.Query;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;
using Meatcorps.Engine.Jobs.Data;

namespace Meatcorps.Engine.Ecs.Query;

public class EcsQuery<T1> where T1 : struct 
{
    private readonly EcsWorld _world;
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    
    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        
        _entitySet = _registry.Entities;
    }

    public EcsQuery<T1> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1> WithProvider(IEntityProvider provider) 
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

public class EcsQuery<T1,T2> where T1 : struct  where T2 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _world.Registry.Register<T2>(type2);
        _componentSparseSet2 = _world.Registry.Get<T2>(type2);
        
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery<T1,T2> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1,T2> WithProvider(IEntityProvider provider) 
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
                try
                {
                    action(ref _entitySet[index], ref _componentSparseSet1[index], ref _componentSparseSet2[index]);
                } 
                catch (Exception e)
                {
                    throw new Exception($"Error while executing query for {typeof(T1)} and {typeof(T2)}", e);
                }
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index]); 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index]); 
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index]); 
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
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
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
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1, ref T2 item2); 
}
//END REPEAT

public class EcsQuery<T1,T2,T3> where T1 : struct  where T2 : struct  where T3 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _world.Registry.Register<T2>(type2);
        _componentSparseSet2 = _world.Registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _world.Registry.Register<T3>(type3);
        _componentSparseSet3 = _world.Registry.Get<T3>(type3);
        
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery<T1,T2,T3> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1,T2,T3> WithProvider(IEntityProvider provider) 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index]); 
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index]); 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index]); 
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index]); 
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
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
        if (_componentSparseSet3.DenseSetCount < primary.Length) 
            primary = _componentSparseSet3.EntitySet;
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
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        if (_componentSparseSet3.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet3.EntitySetArray, _componentSparseSet3.DenseSetCount);
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1, ref T2 item2, ref T3 item3); 
}
//END REPEAT

public class EcsQuery<T1,T2,T3,T4> where T1 : struct  where T2 : struct  where T3 : struct  where T4 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _world.Registry.Register<T2>(type2);
        _componentSparseSet2 = _world.Registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _world.Registry.Register<T3>(type3);
        _componentSparseSet3 = _world.Registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _world.Registry.Register<T4>(type4);
        _componentSparseSet4 = _world.Registry.Get<T4>(type4);
        
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery<T1,T2,T3,T4> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1,T2,T3,T4> WithProvider(IEntityProvider provider) 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index]); 
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index]); 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index]); 
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index]); 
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
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
        if (_componentSparseSet3.DenseSetCount < primary.Length) 
            primary = _componentSparseSet3.EntitySet;
        if (_componentSparseSet4.DenseSetCount < primary.Length) 
            primary = _componentSparseSet4.EntitySet;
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
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        if (_componentSparseSet3.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet3.EntitySetArray, _componentSparseSet3.DenseSetCount);
        if (_componentSparseSet4.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet4.EntitySetArray, _componentSparseSet4.DenseSetCount);
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4); 
}
//END REPEAT

public class EcsQuery<T1,T2,T3,T4,T5> where T1 : struct  where T2 : struct  where T3 : struct  where T4 : struct  where T5 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _world.Registry.Register<T2>(type2);
        _componentSparseSet2 = _world.Registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _world.Registry.Register<T3>(type3);
        _componentSparseSet3 = _world.Registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _world.Registry.Register<T4>(type4);
        _componentSparseSet4 = _world.Registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _world.Registry.Register<T5>(type5);
        _componentSparseSet5 = _world.Registry.Get<T5>(type5);
        
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery<T1,T2,T3,T4,T5> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1,T2,T3,T4,T5> WithProvider(IEntityProvider provider) 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index]); 
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index]); 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index]); 
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index]); 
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
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
        if (_componentSparseSet3.DenseSetCount < primary.Length) 
            primary = _componentSparseSet3.EntitySet;
        if (_componentSparseSet4.DenseSetCount < primary.Length) 
            primary = _componentSparseSet4.EntitySet;
        if (_componentSparseSet5.DenseSetCount < primary.Length) 
            primary = _componentSparseSet5.EntitySet;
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
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        if (_componentSparseSet3.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet3.EntitySetArray, _componentSparseSet3.DenseSetCount);
        if (_componentSparseSet4.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet4.EntitySetArray, _componentSparseSet4.DenseSetCount);
        if (_componentSparseSet5.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet5.EntitySetArray, _componentSparseSet5.DenseSetCount);
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5); 
}
//END REPEAT

public class EcsQuery<T1,T2,T3,T4,T5,T6> where T1 : struct  where T2 : struct  where T3 : struct  where T4 : struct  where T5 : struct  where T6 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<T6> _componentSparseSet6;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _world.Registry.Register<T2>(type2);
        _componentSparseSet2 = _world.Registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _world.Registry.Register<T3>(type3);
        _componentSparseSet3 = _world.Registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _world.Registry.Register<T4>(type4);
        _componentSparseSet4 = _world.Registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _world.Registry.Register<T5>(type5);
        _componentSparseSet5 = _world.Registry.Get<T5>(type5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        _world.Registry.Register<T6>(type6);
        _componentSparseSet6 = _world.Registry.Get<T6>(type6);
        
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery<T1,T2,T3,T4,T5,T6> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1,T2,T3,T4,T5,T6> WithProvider(IEntityProvider provider) 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index]); 
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) || !_componentSparseSet6.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index]); 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index]); 
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) || !_componentSparseSet6.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index]); 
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
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
        if (_componentSparseSet3.DenseSetCount < primary.Length) 
            primary = _componentSparseSet3.EntitySet;
        if (_componentSparseSet4.DenseSetCount < primary.Length) 
            primary = _componentSparseSet4.EntitySet;
        if (_componentSparseSet5.DenseSetCount < primary.Length) 
            primary = _componentSparseSet5.EntitySet;
        if (_componentSparseSet6.DenseSetCount < primary.Length) 
            primary = _componentSparseSet6.EntitySet;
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
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        if (_componentSparseSet3.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet3.EntitySetArray, _componentSparseSet3.DenseSetCount);
        if (_componentSparseSet4.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet4.EntitySetArray, _componentSparseSet4.DenseSetCount);
        if (_componentSparseSet5.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet5.EntitySetArray, _componentSparseSet5.DenseSetCount);
        if (_componentSparseSet6.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet6.EntitySetArray, _componentSparseSet6.DenseSetCount);
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5, ref T6 item6); 
}
//END REPEAT

public class EcsQuery<T1,T2,T3,T4,T5,T6,T7> where T1 : struct  where T2 : struct  where T3 : struct  where T4 : struct  where T5 : struct  where T6 : struct  where T7 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<T6> _componentSparseSet6;
    private readonly ComponentSparseSet<T7> _componentSparseSet7;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _world.Registry.Register<T2>(type2);
        _componentSparseSet2 = _world.Registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _world.Registry.Register<T3>(type3);
        _componentSparseSet3 = _world.Registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _world.Registry.Register<T4>(type4);
        _componentSparseSet4 = _world.Registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _world.Registry.Register<T5>(type5);
        _componentSparseSet5 = _world.Registry.Get<T5>(type5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        _world.Registry.Register<T6>(type6);
        _componentSparseSet6 = _world.Registry.Get<T6>(type6);
        var type7 = EcsComponentRegistry.GetOrRegisterComponentType<T7>();
        _world.Registry.Register<T7>(type7);
        _componentSparseSet7 = _world.Registry.Get<T7>(type7);
        
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery<T1,T2,T3,T4,T5,T6,T7> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1,T2,T3,T4,T5,T6,T7> WithProvider(IEntityProvider provider) 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index]); 
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) || !_componentSparseSet6.ContainsUnsafe(index) || !_componentSparseSet7.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index]); 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index]); 
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) || !_componentSparseSet6.ContainsUnsafe(index) || !_componentSparseSet7.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index]); 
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
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
        if (_componentSparseSet3.DenseSetCount < primary.Length) 
            primary = _componentSparseSet3.EntitySet;
        if (_componentSparseSet4.DenseSetCount < primary.Length) 
            primary = _componentSparseSet4.EntitySet;
        if (_componentSparseSet5.DenseSetCount < primary.Length) 
            primary = _componentSparseSet5.EntitySet;
        if (_componentSparseSet6.DenseSetCount < primary.Length) 
            primary = _componentSparseSet6.EntitySet;
        if (_componentSparseSet7.DenseSetCount < primary.Length) 
            primary = _componentSparseSet7.EntitySet;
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
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        if (_componentSparseSet3.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet3.EntitySetArray, _componentSparseSet3.DenseSetCount);
        if (_componentSparseSet4.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet4.EntitySetArray, _componentSparseSet4.DenseSetCount);
        if (_componentSparseSet5.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet5.EntitySetArray, _componentSparseSet5.DenseSetCount);
        if (_componentSparseSet6.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet6.EntitySetArray, _componentSparseSet6.DenseSetCount);
        if (_componentSparseSet7.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet7.EntitySetArray, _componentSparseSet7.DenseSetCount);
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5, ref T6 item6, ref T7 item7); 
}
//END REPEAT

public class EcsQuery<T1,T2,T3,T4,T5,T6,T7,T8> where T1 : struct  where T2 : struct  where T3 : struct  where T4 : struct  where T5 : struct  where T6 : struct  where T7 : struct  where T8 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<T6> _componentSparseSet6;
    private readonly ComponentSparseSet<T7> _componentSparseSet7;
    private readonly ComponentSparseSet<T8> _componentSparseSet8;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EntityComponentProvider _entityComponentSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private readonly EcsWorld _world;

    public EcsQuery(EcsWorld world)
    {
        _world = world;
        _registry = _world.Registry;
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _world.Registry.Register<T1>(type1);
        _componentSparseSet1 = _world.Registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _world.Registry.Register<T2>(type2);
        _componentSparseSet2 = _world.Registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _world.Registry.Register<T3>(type3);
        _componentSparseSet3 = _world.Registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _world.Registry.Register<T4>(type4);
        _componentSparseSet4 = _world.Registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _world.Registry.Register<T5>(type5);
        _componentSparseSet5 = _world.Registry.Get<T5>(type5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        _world.Registry.Register<T6>(type6);
        _componentSparseSet6 = _world.Registry.Get<T6>(type6);
        var type7 = EcsComponentRegistry.GetOrRegisterComponentType<T7>();
        _world.Registry.Register<T7>(type7);
        _componentSparseSet7 = _world.Registry.Get<T7>(type7);
        var type8 = EcsComponentRegistry.GetOrRegisterComponentType<T8>();
        _world.Registry.Register<T8>(type8);
        _componentSparseSet8 = _world.Registry.Get<T8>(type8);
        
        _entitySet = _world.Registry.Entities;
        _entityComponentSet = _world.Registry.EntityComponents;
    }

    public EcsQuery<T1,T2,T3,T4,T5,T6,T7,T8> WithFilter(ComponentsSignature signature) 
    {
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsQuery<T1,T2,T3,T4,T5,T6,T7,T8> WithProvider(IEntityProvider provider) 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index], ref _componentSparseSet8[index]); 
            }
        }
        else
        {
            foreach (var index in GetPrimary())
            {
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) || !_componentSparseSet6.ContainsUnsafe(index) || !_componentSparseSet7.ContainsUnsafe(index) || !_componentSparseSet8.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index], ref _componentSparseSet8[index]); 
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
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index], ref _componentSparseSet8[index]); 
            }
        }
        
        void Job2(int entity, JobMetaData metaData)
        {
            for (int i = metaData.Start; i < metaData.Start + metaData.Length; i++)
            {
                ref var index = ref data.Item1[i];
                if ( !_componentSparseSet1.ContainsUnsafe(index) || !_componentSparseSet2.ContainsUnsafe(index) || !_componentSparseSet3.ContainsUnsafe(index) || !_componentSparseSet4.ContainsUnsafe(index) || !_componentSparseSet5.ContainsUnsafe(index) || !_componentSparseSet6.ContainsUnsafe(index) || !_componentSparseSet7.ContainsUnsafe(index) || !_componentSparseSet8.ContainsUnsafe(index) ) 
                    continue;
                action(ref _entitySet[index],  ref _componentSparseSet1[index], ref _componentSparseSet2[index], ref _componentSparseSet3[index], ref _componentSparseSet4[index], ref _componentSparseSet5[index], ref _componentSparseSet6[index], ref _componentSparseSet7[index], ref _componentSparseSet8[index]); 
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
        if (_componentSparseSet2.DenseSetCount < primary.Length) 
            primary = _componentSparseSet2.EntitySet;
        if (_componentSparseSet3.DenseSetCount < primary.Length) 
            primary = _componentSparseSet3.EntitySet;
        if (_componentSparseSet4.DenseSetCount < primary.Length) 
            primary = _componentSparseSet4.EntitySet;
        if (_componentSparseSet5.DenseSetCount < primary.Length) 
            primary = _componentSparseSet5.EntitySet;
        if (_componentSparseSet6.DenseSetCount < primary.Length) 
            primary = _componentSparseSet6.EntitySet;
        if (_componentSparseSet7.DenseSetCount < primary.Length) 
            primary = _componentSparseSet7.EntitySet;
        if (_componentSparseSet8.DenseSetCount < primary.Length) 
            primary = _componentSparseSet8.EntitySet;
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
        if (_componentSparseSet2.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet2.EntitySetArray, _componentSparseSet2.DenseSetCount);
        if (_componentSparseSet3.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet3.EntitySetArray, _componentSparseSet3.DenseSetCount);
        if (_componentSparseSet4.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet4.EntitySetArray, _componentSparseSet4.DenseSetCount);
        if (_componentSparseSet5.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet5.EntitySetArray, _componentSparseSet5.DenseSetCount);
        if (_componentSparseSet6.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet6.EntitySetArray, _componentSparseSet6.DenseSetCount);
        if (_componentSparseSet7.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet7.EntitySetArray, _componentSparseSet7.DenseSetCount);
        if (_componentSparseSet8.DenseSetCount < primary.Item2) 
            primary = (_componentSparseSet8.EntitySetArray, _componentSparseSet8.DenseSetCount);
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5, ref T6 item6, ref T7 item7, ref T8 item8); 
}
//END REPEAT

