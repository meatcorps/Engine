//GENERATED CODE, DO NOT EDIT use CodeGenerator.cs!

using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Providers;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Query;


public class EcsTree2GroupQuery<TGroup1,TGroup2,T1> where TGroup1 : struct where TGroup2 : struct where T1 : struct 
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet2;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type2);
        _componentSparseSet2 = _registry.Get<T1>(type2);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1> WithGroupFilter(ComponentsSignature signature)
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1> WithItemFilter(ComponentsSignature signature)
    {
        signature = signature.Include<T1>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];
                
                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2, ref _componentSparseSet2[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];
                
                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if (!_componentSparseSet2.ContainsUnsafe(subItem)) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2, ref _componentSparseSet2[subItem]); 
                }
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
        
        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2, ref T1 item1); 
}

public class EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2> where TGroup1 : struct where TGroup2 : struct where T1 : struct   where T2 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _registry.Register<T2>(type2);
        _componentSparseSet2 = _registry.Get<T2>(type2);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2> WithGroupFilter(ComponentsSignature signature) 
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2> WithItemFilter(ComponentsSignature signature) 
    {   
        signature = signature.Include<T1>();
        signature = signature.Include<T2>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if ( !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem)  ) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem]); 
                }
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

        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2,  ref T1 item1, ref T2 item2); 
}
//END REPEAT

public class EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3> where TGroup1 : struct where TGroup2 : struct where T1 : struct   where T2 : struct   where T3 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _registry.Register<T2>(type2);
        _componentSparseSet2 = _registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _registry.Register<T3>(type3);
        _componentSparseSet3 = _registry.Get<T3>(type3);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3> WithGroupFilter(ComponentsSignature signature) 
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3> WithItemFilter(ComponentsSignature signature) 
    {   
        signature = signature.Include<T1>();
        signature = signature.Include<T2>();
        signature = signature.Include<T3>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if ( !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem) || !_componentSparseSet3.ContainsUnsafe(subItem)  ) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem]); 
                }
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

        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2,  ref T1 item1, ref T2 item2, ref T3 item3); 
}
//END REPEAT

public class EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4> where TGroup1 : struct where TGroup2 : struct where T1 : struct   where T2 : struct   where T3 : struct   where T4 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _registry.Register<T2>(type2);
        _componentSparseSet2 = _registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _registry.Register<T3>(type3);
        _componentSparseSet3 = _registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _registry.Register<T4>(type4);
        _componentSparseSet4 = _registry.Get<T4>(type4);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4> WithGroupFilter(ComponentsSignature signature) 
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4> WithItemFilter(ComponentsSignature signature) 
    {   
        signature = signature.Include<T1>();
        signature = signature.Include<T2>();
        signature = signature.Include<T3>();
        signature = signature.Include<T4>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if ( !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem) || !_componentSparseSet3.ContainsUnsafe(subItem) || !_componentSparseSet4.ContainsUnsafe(subItem)  ) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem]); 
                }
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

        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4); 
}
//END REPEAT

public class EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5> where TGroup1 : struct where TGroup2 : struct where T1 : struct   where T2 : struct   where T3 : struct   where T4 : struct   where T5 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _registry.Register<T2>(type2);
        _componentSparseSet2 = _registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _registry.Register<T3>(type3);
        _componentSparseSet3 = _registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _registry.Register<T4>(type4);
        _componentSparseSet4 = _registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _registry.Register<T5>(type5);
        _componentSparseSet5 = _registry.Get<T5>(type5);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5> WithGroupFilter(ComponentsSignature signature) 
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5> WithItemFilter(ComponentsSignature signature) 
    {   
        signature = signature.Include<T1>();
        signature = signature.Include<T2>();
        signature = signature.Include<T3>();
        signature = signature.Include<T4>();
        signature = signature.Include<T5>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if ( !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem) || !_componentSparseSet3.ContainsUnsafe(subItem) || !_componentSparseSet4.ContainsUnsafe(subItem) || !_componentSparseSet5.ContainsUnsafe(subItem)  ) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem]); 
                }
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

        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5); 
}
//END REPEAT

public class EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6> where TGroup1 : struct where TGroup2 : struct where T1 : struct   where T2 : struct   where T3 : struct   where T4 : struct   where T5 : struct   where T6 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<T6> _componentSparseSet6;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _registry.Register<T2>(type2);
        _componentSparseSet2 = _registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _registry.Register<T3>(type3);
        _componentSparseSet3 = _registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _registry.Register<T4>(type4);
        _componentSparseSet4 = _registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _registry.Register<T5>(type5);
        _componentSparseSet5 = _registry.Get<T5>(type5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        _registry.Register<T6>(type6);
        _componentSparseSet6 = _registry.Get<T6>(type6);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6> WithGroupFilter(ComponentsSignature signature) 
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6> WithItemFilter(ComponentsSignature signature) 
    {   
        signature = signature.Include<T1>();
        signature = signature.Include<T2>();
        signature = signature.Include<T3>();
        signature = signature.Include<T4>();
        signature = signature.Include<T5>();
        signature = signature.Include<T6>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem], ref _componentSparseSet6[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if ( !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem) || !_componentSparseSet3.ContainsUnsafe(subItem) || !_componentSparseSet4.ContainsUnsafe(subItem) || !_componentSparseSet5.ContainsUnsafe(subItem) || !_componentSparseSet6.ContainsUnsafe(subItem)  ) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem], ref _componentSparseSet6[subItem]); 
                }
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

        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5, ref T6 item6); 
}
//END REPEAT

public class EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7> where TGroup1 : struct where TGroup2 : struct where T1 : struct   where T2 : struct   where T3 : struct   where T4 : struct   where T5 : struct   where T6 : struct   where T7 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<T6> _componentSparseSet6;
    private readonly ComponentSparseSet<T7> _componentSparseSet7;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _registry.Register<T2>(type2);
        _componentSparseSet2 = _registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _registry.Register<T3>(type3);
        _componentSparseSet3 = _registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _registry.Register<T4>(type4);
        _componentSparseSet4 = _registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _registry.Register<T5>(type5);
        _componentSparseSet5 = _registry.Get<T5>(type5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        _registry.Register<T6>(type6);
        _componentSparseSet6 = _registry.Get<T6>(type6);
        var type7 = EcsComponentRegistry.GetOrRegisterComponentType<T7>();
        _registry.Register<T7>(type7);
        _componentSparseSet7 = _registry.Get<T7>(type7);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7> WithGroupFilter(ComponentsSignature signature) 
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7> WithItemFilter(ComponentsSignature signature) 
    {   
        signature = signature.Include<T1>();
        signature = signature.Include<T2>();
        signature = signature.Include<T3>();
        signature = signature.Include<T4>();
        signature = signature.Include<T5>();
        signature = signature.Include<T6>();
        signature = signature.Include<T7>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem], ref _componentSparseSet6[subItem], ref _componentSparseSet7[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if ( !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem) || !_componentSparseSet3.ContainsUnsafe(subItem) || !_componentSparseSet4.ContainsUnsafe(subItem) || !_componentSparseSet5.ContainsUnsafe(subItem) || !_componentSparseSet6.ContainsUnsafe(subItem) || !_componentSparseSet7.ContainsUnsafe(subItem)  ) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem], ref _componentSparseSet6[subItem], ref _componentSparseSet7[subItem]); 
                }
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

        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5, ref T6 item6, ref T7 item7); 
}
//END REPEAT

public class EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7,T8> where TGroup1 : struct where TGroup2 : struct where T1 : struct   where T2 : struct   where T3 : struct   where T4 : struct   where T5 : struct   where T6 : struct   where T7 : struct   where T8 : struct  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    private readonly ComponentSparseSet<T2> _componentSparseSet2;
    private readonly ComponentSparseSet<T3> _componentSparseSet3;
    private readonly ComponentSparseSet<T4> _componentSparseSet4;
    private readonly ComponentSparseSet<T5> _componentSparseSet5;
    private readonly ComponentSparseSet<T6> _componentSparseSet6;
    private readonly ComponentSparseSet<T7> _componentSparseSet7;
    private readonly ComponentSparseSet<T8> _componentSparseSet8;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery(EcsWorld world)
    {
        _registry = world.Registry;
        _treeService = world.TreeService;
        _entityComponentSet = world.Registry.EntityComponents;
        var Gtype1 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup1>();
        _registry.Register<TGroup1>(Gtype1);
        _groupComponentSparseSet1 = _registry.Get<TGroup1>(Gtype1);
        var Gtype2 = EcsComponentRegistry.GetOrRegisterComponentType<TGroup2>();
        _registry.Register<TGroup2>(Gtype2);
        _groupComponentSparseSet2 = _registry.Get<TGroup2>(Gtype2);
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        var type2 = EcsComponentRegistry.GetOrRegisterComponentType<T2>();
        _registry.Register<T2>(type2);
        _componentSparseSet2 = _registry.Get<T2>(type2);
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T3>();
        _registry.Register<T3>(type3);
        _componentSparseSet3 = _registry.Get<T3>(type3);
        var type4 = EcsComponentRegistry.GetOrRegisterComponentType<T4>();
        _registry.Register<T4>(type4);
        _componentSparseSet4 = _registry.Get<T4>(type4);
        var type5 = EcsComponentRegistry.GetOrRegisterComponentType<T5>();
        _registry.Register<T5>(type5);
        _componentSparseSet5 = _registry.Get<T5>(type5);
        var type6 = EcsComponentRegistry.GetOrRegisterComponentType<T6>();
        _registry.Register<T6>(type6);
        _componentSparseSet6 = _registry.Get<T6>(type6);
        var type7 = EcsComponentRegistry.GetOrRegisterComponentType<T7>();
        _registry.Register<T7>(type7);
        _componentSparseSet7 = _registry.Get<T7>(type7);
        var type8 = EcsComponentRegistry.GetOrRegisterComponentType<T8>();
        _registry.Register<T8>(type8);
        _componentSparseSet8 = _registry.Get<T8>(type8);
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7,T8> WithGroupFilter(ComponentsSignature signature) 
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7,T8> WithItemFilter(ComponentsSignature signature) 
    {   
        signature = signature.Include<T1>();
        signature = signature.Include<T2>();
        signature = signature.Include<T3>();
        signature = signature.Include<T4>();
        signature = signature.Include<T5>();
        signature = signature.Include<T6>();
        signature = signature.Include<T7>();
        signature = signature.Include<T8>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7,T8> WithProvider(IEntityProvider provider) 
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
   
        if (_containsComponentCollectionProvider)
        {
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    ref var bitSet = ref _largeBitsSet[subItem];
                    if (!bitSet.HasAny(_itemSignature.IncludedBits) || bitSet.HasAny(_itemSignature.ExcludedBits)) 
                        continue;
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem], ref _componentSparseSet6[subItem], ref _componentSparseSet7[subItem], ref _componentSparseSet8[subItem]); 
                }
            }
        }
        else
        {
            
            foreach (var index in GetPrimary())
            {
                ref var groupEntity = ref _entitySet[index];
                
                if (!_treeSparseSet.ContainsUnsafe(index) || !_groupComponentSparseSet1.ContainsUnsafe(index)|| !_groupComponentSparseSet2.ContainsUnsafe(index))
                    continue;
                
                ref var groupComponent = ref _groupComponentSparseSet1[index];
                ref var groupComponent2 = ref _groupComponentSparseSet2[index];

                foreach (var subItem in _treeService.TreeCacheService.GetTreeList(groupEntity.Id))
                {
                    if ( !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem) || !_componentSparseSet3.ContainsUnsafe(subItem) || !_componentSparseSet4.ContainsUnsafe(subItem) || !_componentSparseSet5.ContainsUnsafe(subItem) || !_componentSparseSet6.ContainsUnsafe(subItem) || !_componentSparseSet7.ContainsUnsafe(subItem) || !_componentSparseSet8.ContainsUnsafe(subItem)  ) 
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2,  ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem], ref _componentSparseSet3[subItem], ref _componentSparseSet4[subItem], ref _componentSparseSet5[subItem], ref _componentSparseSet6[subItem], ref _componentSparseSet7[subItem], ref _componentSparseSet8[subItem]); 
                }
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

        var primary = _groupComponentSparseSet1.EntitySet;
        
        if (_groupComponentSparseSet2.DenseSetCount < primary.Length) 
            primary = _groupComponentSparseSet2.EntitySet;
        
        return primary;
    }
    
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2,  ref T1 item1, ref T2 item2, ref T3 item3, ref T4 item4, ref T5 item5, ref T6 item6, ref T7 item7, ref T8 item8); 
}
//END REPEAT


public static class EcsTree2GroupQueryExtensions
{
    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1>(world);
    }
//END REPEAT

    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1,T2>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
        where T2 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2>(world);
    }
//END REPEAT

    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
        where T2 : struct 
        where T3 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3>(world);
    }
//END REPEAT

    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
        where T2 : struct 
        where T3 : struct 
        where T4 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4>(world);
    }
//END REPEAT

    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
        where T2 : struct 
        where T3 : struct 
        where T4 : struct 
        where T5 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5>(world);
    }
//END REPEAT

    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
        where T2 : struct 
        where T3 : struct 
        where T4 : struct 
        where T5 : struct 
        where T6 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6>(world);
    }
//END REPEAT

    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
        where T2 : struct 
        where T3 : struct 
        where T4 : struct 
        where T5 : struct 
        where T6 : struct 
        where T7 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7>(world);
    }
//END REPEAT

    public static EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7,T8> 
        CreateTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7,T8>(this EcsWorld world) 
        where TGroup1 : struct  
        where TGroup2 : struct  
        where T1 : struct 
        where T2 : struct 
        where T3 : struct 
        where T4 : struct 
        where T5 : struct 
        where T6 : struct 
        where T7 : struct 
        where T8 : struct 
    {
        return new EcsTree2GroupQuery<TGroup1,TGroup2,T1,T2,T3,T4,T5,T6,T7,T8>(world);
    }
//END REPEAT

}
