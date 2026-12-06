using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Query;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsTreeCacheService: IDisposable
{
    private readonly Dictionary<int, FastUnorderedList<int>> _treeFlatEntityListPerEntity = new();
    
    // Lookup 
    private readonly Dictionary<int, (int entityId, int position, int parent)> _lookup = new();
    private readonly EcsWorld _world;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private readonly EcsQuery<EcsTreeComponent> _query;

    public EcsTreeCacheService(EcsWorld world)
    {
        _world = world;
        var type = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _treeSparseSet = _world.Registry.Get<EcsTreeComponent>(type);
        _treeSparseSet.OnComponentRemoved += TreeSparseSetOnOnComponentRemoved;
        _query = _world.CreateQuery<EcsTreeComponent>();
    }

    public void AddTreeItem(int entityId, int parent)
    {
        if (parent == 0)
            return;
        
        if (!_treeFlatEntityListPerEntity.TryGetValue(parent, out var list))
        {
            list = new FastUnorderedList<int>(32, true);
            _treeFlatEntityListPerEntity[parent] = list;
        }

        if (_lookup.TryGetValue(entityId, out var data))
        {
            if (data.parent == parent)
                return;
        }

        list.Add(entityId);
        var itemIndex = list.Count - 1;
        _lookup[entityId] = (entityId, itemIndex, parent);
    }

    public void RemoveTreeItem(int entityId)
    {
        if (!_lookup.TryGetValue(entityId, out var data))
            return;
    
        var (_, index, parent) = data;
    
        if (!_treeFlatEntityListPerEntity.TryGetValue(parent, out var list))
            return;
    
        list.RemoveAt(index);
        _lookup.Remove(entityId);
    
        if (index >= list.Count)
            return;
    
        var swappedEntityId = list[index];
        _lookup[swappedEntityId] = (swappedEntityId, index, parent);
    }

    private void TreeSparseSetOnOnComponentRemoved(int entityId, EcsComponentType arg2)
    {
        if (!_treeSparseSet.ContainsUnsafe(entityId))
            return;
        RemoveTreeItem(entityId);
    }

    public void RecursiveTreeCallBack(int entityId, Action<int> callback)
    {
        var list = GetTreeList(entityId);
        if (list.IsEmpty)
            return;

        foreach (var id in list)
        {
            RecursiveTreeCallBack(id, callback);
            callback(id);
        }
    }

    public ReadOnlySpan<int> GetTreeList(int entityId)
    {
        if (!_treeFlatEntityListPerEntity.TryGetValue(entityId, out var list))
            return default;
        
        return list.AsSpan;
    }
    
    public void Clear()
    {
        _lookup.Clear();
        foreach (var list in _treeFlatEntityListPerEntity)
            list.Value.Dispose();
        
        _treeFlatEntityListPerEntity.Clear();
    }

    public void Dispose()
    {
        foreach (var list in _treeFlatEntityListPerEntity)
            list.Value.Dispose();
        _treeSparseSet.OnComponentRemoved -= TreeSparseSetOnOnComponentRemoved;
    }
}