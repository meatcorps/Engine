using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Data.Collections;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsRelationShips: IDisposable, IEcsPreUpdate
{
    private readonly EcsWorld _world;
    private RelationDataSet _relationDataSet;
    private FastUnorderedList<RelationPair> _queryBuffer = new(64, true);
    private AddNewClonedRelations _addNewClonedRelations;

    internal RelationDataSet RelationDataSet => _relationDataSet;
    
    public EcsRelationShips(EcsWorld world)
    {
        _world = world;    
        _relationDataSet = new RelationDataSet(world);
        _relationDataSet.World = _world;
        _world.CycleService.Register(this);
        _addNewClonedRelations = new AddNewClonedRelations(_world.Registry, _relationDataSet, _world.TreeService);
        _world.Registry.OnComponentRemoved += OnComponentRemoved;
        _world.TreeService.RemapOnCloning += TreeServiceOnRemapOnCloning;
    }

    private void TreeServiceOnRemapOnCloning(EcsWorldProxy world, EcsWorldProxy sourceWorld, int obj)
    {
        _addNewClonedRelations.SetRelationDataSet(sourceWorld.World.Relations.RelationDataSet);
        world.World.Registry.EntityComponents.GetAllComponents(obj, ref _addNewClonedRelations);
    }
    
    private struct AddNewClonedRelations: IGetAllFlagsReturnable
    {
        private readonly EcsRegistry _registry;
        private RelationDataSet _relationDataSet;
        private RelationDataSet _targetRelationDataSet;
        private readonly SparseSet _remapValues;

        public AddNewClonedRelations(EcsRegistry registry, RelationDataSet relationDataSet, EcsTreeService treeService)
        {
            _registry = registry;
            _targetRelationDataSet = relationDataSet;
            _relationDataSet = relationDataSet;
            _remapValues = treeService.CloningInProgress;
        }

        public void SetRelationDataSet(RelationDataSet relationDataSet)
        {
            _relationDataSet = relationDataSet;
        }
        
        public void NextFlag(int index)
        {
            if (!_relationDataSet.Has(index))
                return;
            foreach (var pair in _relationDataSet[index])
            {
                if (_remapValues.ContainsUnsafe(pair.Entity1) && _remapValues.ContainsUnsafe(pair.Entity2))
                    _targetRelationDataSet.Add(new RelationPair(index, _remapValues[pair.Entity1], _remapValues[pair.Entity2], false));
            }
        }
    }

    public void AddRelation<T>(RelationPair pair, T component = default) where T : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        
        if (pair.Group != type.Index)
            throw new ArgumentException("Relation pair group must be the same as the component type index");
        
        if (!_world.Registry.Has(pair.Entity1, type))
            _world.Registry.Register(pair.Entity1, type, component);
        if (!_world.Registry.Has(pair.Entity2, type))
            _world.Registry.Register(pair.Entity2, type, component);
        
        _relationDataSet.Add(pair);
    }

    public void AddRelation(RelationPair pair)
    {
        var type = EcsComponentRegistry.GetComponentUnsafe(pair.Group);
        
        if (!_world.Registry.Has(pair.Entity1, type))
            _world.Registry.Register(pair.Entity1, type);
        if (!_world.Registry.Has(pair.Entity2, type))
            _world.Registry.Register(pair.Entity2, type);
        
        _relationDataSet.Add(pair);
    }

    public void Clear()
    {
        _queryBuffer.Clear();
        _relationDataSet.Clear();
    }
    
    public void RemoveRelation(RelationPair pair)
    {
        _relationDataSet.Remove(pair);
    }

    public bool HasRelation(RelationPair pair)
    {
        return _relationDataSet.Contains(pair);   
    }
    
    public AllRelationIterator AllGroups()
    {
        return _relationDataSet.AllGroups();
    }

    public ReadOnlySpan<RelationPair> GetAllRelationsBasedOnEntity(EcsEntity entity)
    {
        _queryBuffer.Clear();

        foreach (var group in _relationDataSet.AllGroups())
        {
            var span = _relationDataSet[group];
            for (int i = 0; i < span.Length; i++)
            {
                ref readonly var pair = ref span[i];
                if (pair.Entity1 == entity.Id || pair.Entity2 == entity.Id)
                    _queryBuffer.Add(pair);
            }
        }

        return _queryBuffer.AsSpan;
    }

    public ReadOnlySpan<RelationPair> AllRelationsInGroup<T>() where T : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        return _relationDataSet[type.Index];
    }

    public ReadOnlySpan<RelationPair> AllRelationsInGroup(EcsComponentType type)
    {
        return _relationDataSet[type.Index];
    }

    private void OnComponentRemoved(int entityId, EcsComponentType arg2)
    {
        _relationDataSet.Remove(arg2.Index, entityId);
    }

    public void PreUpdate(float deltaTime)
    {
        _relationDataSet.Index();
    }

    public void Dispose()
    {
        _relationDataSet.Dispose();
        _queryBuffer.Dispose();
        _world.CycleService.Unregister(this);
        _world.TreeService.RemapOnCloning -= TreeServiceOnRemapOnCloning;
    }
}

public static class EcsRelationShipsExtensions
{
    public static void AddRelationsDirectedPair<T>(this EcsEntity entity, EcsEntity other, T component = default)
        where T : struct
    {
        var pair = RelationPair.CreateDirectedPair<T>(entity, other);
        entity.World.Relations.AddRelation(pair, component);
    }
    
    public static void AddRelationsUndirectedPair<T>(this EcsEntity entity, EcsEntity other, T component = default)
        where T : struct
    {
        var pair = RelationPair.CreateUndirectedPair<T>(entity, other);
        entity.World.Relations.AddRelation(pair, component);
    }
    
    public static void RemoveRelationsDirectedPair<T>(this EcsEntity entity, EcsEntity other)
        where T : struct
    {
        var pair = RelationPair.CreateDirectedPair<T>(entity, other);
        entity.World.Relations.RemoveRelation(pair);
    }
    
    public static void RemoveRelationsUndirectedPair<T>(this EcsEntity entity, EcsEntity other)
        where T : struct
    {
        var pair = RelationPair.CreateUndirectedPair<T>(entity, other);
        entity.World.Relations.RemoveRelation(pair);   
    }
    
    public static void AddRelationsDirectedPairJob<T>(this EcsEntity entity, EcsEntity other, T component = default)
        where T : struct
    {
        var pair = RelationPair.CreateDirectedPair<T>(entity, other);
        entity.World.CommandBuffer.CustomAction(new AddRelationPack(pair));
    }
    
    public static void AddRelationsUndirectedPairJob<T>(this EcsEntity entity, EcsEntity other, T component = default)
        where T : struct
    {
        var pair = RelationPair.CreateUndirectedPair<T>(entity, other);
        entity.World.CommandBuffer.CustomAction(new AddRelationPack(pair));
    }
    
    public static void RemoveRelationsDirectedPairJob<T>(this EcsEntity entity, EcsEntity other)
        where T : struct
    {
        var pair = RelationPair.CreateDirectedPair<T>(entity, other);
        entity.World.CommandBuffer.CustomActionRemove(new RemoveRelationPack(pair));
    }
    
    public static void RemoveRelationsUndirectedPairJob<T>(this EcsEntity entity, EcsEntity other)
        where T : struct
    {
        var pair = RelationPair.CreateUndirectedPair<T>(entity, other);
        entity.World.CommandBuffer.CustomActionRemove(new RemoveRelationPack(pair)); 
    }

    public static ReadOnlySpan<RelationPair> GetRelations(this EcsEntity entity)
    {
        return entity.World.Relations.GetAllRelationsBasedOnEntity(entity);
    }
    
    public static ReadOnlySpan<RelationPair> GetRelations<T>(this EcsWorld world)
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        return world.Relations.AllRelationsInGroup(type);
    }
}

public struct AddRelationPack: IComponentPack
{
    private readonly RelationPair _pair;
    
    public AddRelationPack (RelationPair pair)
    {
        _pair = pair;
    }
    
    public void Place(EcsWorld world)
    {
        world.Relations.AddRelation(_pair);
    }
}



public struct RemoveRelationPack: IComponentPack
{
    private readonly RelationPair _pair;
    
    public RemoveRelationPack(RelationPair pair)
    {
        _pair = pair;
    }
    
    public void Place(EcsWorld world)
    {
        world.Relations.RemoveRelation(_pair);
    }
}

