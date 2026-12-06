using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Providers;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Query;


internal class EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1> where TGroup1 : struct where TGroup2 : struct where T1 : struct 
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

    public EcsTree2GroupQuery_TEMPLATE(EcsWorld world)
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

    public EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1> WithGroupFilter(ComponentsSignature signature)
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1> WithItemFilter(ComponentsSignature signature)
    {
        signature = signature.Include<T1>();
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1> WithProvider(IEntityProvider provider) 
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

//START REPEAT=2-8
//START_FROM:1
internal class EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1,T2> where TGroup1 : struct where TGroup2 : struct where T1 : struct where T2 : struct //CHANGEINLINE: T1,T2<>T_X_<>,|||where T1 : struct where T2 : struct<>where T_X_ : struct <>  
{
    private readonly EcsRegistry _registry;
    private readonly ComponentSparseSet<TGroup1> _groupComponentSparseSet1;
    private readonly ComponentSparseSet<TGroup2> _groupComponentSparseSet2;
    //REPEAT_BLOCK: 1<>_X_
    private readonly ComponentSparseSet<T1> _componentSparseSet1;
    //END_REPEAT_BLOCK
    private readonly ComponentSparseSet<T2> _componentSparseSet2; //DISCARD
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly ComponentSparseSet<EcsEntity> _entitySet;
    private readonly EcsTreeService _treeService;   
    private readonly ComponentSparseSet<LargeBits> _largeBitsSet;
    private List<IEntityProvider> _providers = new List<IEntityProvider>();

    public bool Enabled { get; set; } = true;
    private bool _containsComponentCollectionProvider;
    private ComponentsSignature _itemSignature;
    private readonly EntityComponentProvider _entityComponentSet;

    public EcsTree2GroupQuery_TEMPLATE(EcsWorld world)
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
        //REPEAT_BLOCK: 1<>_X_
        var type1 = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        _registry.Register<T1>(type1);
        _componentSparseSet1 = _registry.Get<T1>(type1);
        //END_REPEAT_BLOCK
        var type3 = EcsComponentRegistry.GetOrRegisterComponentType<T2>(); //DISCARD 
        _registry.Register<T2>(type3);//DISCARD
        _componentSparseSet2 = _registry.Get<T2>(type3);//DISCARD
        var treeType = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _registry.Register<EcsTreeComponent>(treeType);
        _treeSparseSet = _registry.Get<EcsTreeComponent>(treeType);
        _entitySet = _registry.Entities;
        _largeBitsSet = _entityComponentSet.ComponentSparseSet;
    }

    public EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1,T2> WithGroupFilter(ComponentsSignature signature) //CHANGEINLINE: T1,T2<>T_X_<>,
    {
        signature = signature.Include<EcsTreeComponent>();
        signature = signature.Include<TGroup1>();
        signature = signature.Include<TGroup2>();
        return WithProvider(_registry.ComponentCollectionManager.GetProvider(signature));
    }

    public EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1,T2> WithItemFilter(ComponentsSignature signature) //CHANGEINLINE: T1,T2<>T_X_<>,
    {   
        //REPEAT_BLOCK: 1<>_X_
        signature = signature.Include<T1>();
        //END_REPEAT_BLOCK
        signature = signature.Include<T2>();//DISCARD
        _itemSignature = signature;
        _containsComponentCollectionProvider = true;
        return this;
    }

    public EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1,T2> WithProvider(IEntityProvider provider) //CHANGEINLINE: T1,T2<>T_X_<>,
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
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2, ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem]); //CHANGEINLINE: ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem]<> ref _componentSparseSet_X_[subItem]<>,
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
                    if (!_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem) ) //CHANGEINLINE: !_componentSparseSet1.ContainsUnsafe(subItem) || !_componentSparseSet2.ContainsUnsafe(subItem)<> !_componentSparseSet_X_.ContainsUnsafe(subItem) <>||
                        continue;
                    
                    action(ref groupEntity, ref _entitySet[subItem], ref groupComponent, ref groupComponent2, ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem]); //CHANGEINLINE: ref _componentSparseSet1[subItem], ref _componentSparseSet2[subItem]<> ref _componentSparseSet_X_[subItem]<>,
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
    
    //START_FROM:1
    public delegate void QueryDelegate(ref EcsEntity entity1, ref EcsEntity entity2, ref TGroup1 groupItem1, ref TGroup2 groupItem2, ref T1 item1, ref T2 item2); //CHANGEINLINE: ref T1 item1, ref T2 item2<> ref T_X_ item_X_<>,
}
//END REPEAT

internal static class EcsTree2GroupQueryExtensions_TEMPLATE
{
    //START REPEAT=1-8
    //START_FROM:1
    public static EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1> //CHANGEINLINE: T1<>T_X_<>,
        CreateTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1>(this EcsWorld world) //CHANGEINLINE: T1<>T_X_<>,
        where TGroup1 : struct  
        where TGroup2 : struct  
        //REPEAT_BLOCK: 1<>_X_
        where T1 : struct 
        //END_REPEAT_BLOCK
    {
        return new EcsTree2GroupQuery_TEMPLATE<TGroup1,TGroup2,T1>(world);//CHANGEINLINE: T1<>T_X_<>,
    }
//END REPEAT
}