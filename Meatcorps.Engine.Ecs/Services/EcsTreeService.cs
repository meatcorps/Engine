using System.Text;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Data.Collections;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Providers;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsTreeService : IDisposable
{
    private readonly EcsWorld _world;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private bool _blockEvents;
    private readonly SparseSet _cloningInProgress = new SparseSet(256);
    private readonly FastUnorderedList<int> _toClone = new FastUnorderedList<int>(256, true);

    private readonly FastUnorderedList<(EcsEntity, EcsEntity)> _eventTriggers =
        new FastUnorderedList<(EcsEntity, EcsEntity)>(256, true);

    private readonly EntityComponentProvider _componentProvider;

    public event Action<EcsWorldProxy, EcsWorldProxy, int>? RemapOnCloning;
    public event Action<int>? TreeParentChanged;
    public event Action<int>? TreeChildAdded;

    public SparseSet CloningInProgress => _cloningInProgress;
    public EcsTreeCacheService TreeCacheService { get; }

    public EcsTreeService(EcsWorld world)
    {
        _world = world;
        var type = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _world.Registry.Register<EcsTreeComponent>(type);
        _treeSparseSet = _world.Registry.Get<EcsTreeComponent>(type);
        TreeCacheService = new EcsTreeCacheService(world);
        _componentProvider = world.Registry.EntityComponents;
        _treeSparseSet.OnComponentRemoved += TreeSparseSetOnOnComponentRemoved;
        _world.CloningService.OnEntityCloned += OnEntityCloned;
    }

    private void OnEntityCloned(int oldId, int newId)
    {
        if (_blockEvents || !_treeSparseSet.ContainsUnsafe(newId))
            return;

        ref var treeData = ref _treeSparseSet[newId];

        if (_treeSparseSet.ContainsUnsafe(oldId))
        {
            ref var previousSibling = ref _treeSparseSet[oldId];
            previousSibling.NextSibling = newId;
        }

        if (treeData.NextSibling > 0 && _treeSparseSet.ContainsUnsafe(treeData.NextSibling))
        {
            ref var nextSibling = ref _treeSparseSet[treeData.NextSibling];
            nextSibling.PreviousSibling = newId;
        }

        treeData.PreviousSibling = oldId;

        if (treeData.Parent > 0 && _treeSparseSet.ContainsUnsafe(treeData.Parent))
        {
            ref var parentTree = ref _treeSparseSet[treeData.Parent];
            if (parentTree.LastChild == oldId)
                parentTree.LastChild = newId;
        }
    }

    public int GetParentWithComponent(int entityId, EcsComponentType type)
    {
        if (!_treeSparseSet.ContainsUnsafe(entityId))
            return 0;
        ref var treeData = ref _treeSparseSet[entityId];
        var currentId = treeData.Parent;
        while (currentId > 0 && !_componentProvider.HasComponent(currentId, type))
            currentId = _treeSparseSet[currentId].Parent;
        return currentId;
    }

    public int GetParent(int entityId)
    {
        if (!_treeSparseSet.ContainsUnsafe(entityId))
            return 0;
        return _treeSparseSet[entityId].Parent;
    }

    private void TreeSparseSetOnOnComponentRemoved(int entityId, EcsComponentType type)
    {
        if (_blockEvents || !_treeSparseSet.ContainsUnsafe(entityId))
            return;
        ref var childTree = ref _treeSparseSet[entityId];
        if (childTree.Parent > 0 && _treeSparseSet.ContainsUnsafe(childTree.Parent))
        {
            ref var parentTree = ref _treeSparseSet[childTree.Parent];
            if (parentTree.FirstChild == entityId)
                parentTree.FirstChild = childTree.NextSibling;
            if (parentTree.LastChild == entityId)
                parentTree.LastChild = childTree.PreviousSibling;
        }

        if (childTree.PreviousSibling > 0 && _treeSparseSet.ContainsUnsafe(childTree.PreviousSibling))
        {
            ref var previousSibling = ref _treeSparseSet[childTree.PreviousSibling];
            previousSibling.NextSibling = childTree.NextSibling;
        }

        if (childTree.NextSibling > 0 && _treeSparseSet.ContainsUnsafe(childTree.NextSibling))
        {
            ref var nextSibling = ref _treeSparseSet[childTree.NextSibling];
            nextSibling.PreviousSibling = childTree.PreviousSibling;
        }
    }

    public void RemoveRecursive(EcsEntity entity)
    {
        _blockEvents = true;
        foreach (var child in GetChildrenRecursive(entity))
            _world.Registry.Remove(child.Item1);

        _blockEvents = false;
        entity.Remove();
    }

    public void RemoveRecursiveJob(EcsEntity entity)
    {
        foreach (var child in GetChildrenRecursive(entity))
            _world.CommandBuffer.DestroyEntity(new EcsEntity(_world.Id, child.Item1));

        _world.CommandBuffer.DestroyEntity(entity);
    }

    public EcsEntity CloneRecursive(EcsEntity source)
    {
        _cloningInProgress.Clear();
        _toClone.Clear();
        _eventTriggers.Clear();
        var newEntity = _world.CloningService.CloneEntityNoEvents(ref source);
        _cloningInProgress.Add(source.Id, newEntity.Id);
        _eventTriggers.Add((source, newEntity));

        if (source.World.TreeService._treeSparseSet.ContainsUnsafe(source.Id))
            foreach (var child in source.World.TreeService.GetChildrenRecursive(source))
                _toClone.Add(child.Item1);
        else
        {
            _world.CloningService.SendEntityCloneEvents(source, newEntity);
            return newEntity;
        }

        _blockEvents = true;
        foreach (var item in _toClone.AsSpan)
        {
            var sourceChild = new EcsEntity(source.WorldId, item);
            var entity = _world.CloningService.CloneEntityNoEvents(ref sourceChild);
            _cloningInProgress.Add(item, entity.Id);
            _eventTriggers.Add((sourceChild, entity));
        }

        _blockEvents = false;

        foreach (var item in _cloningInProgress.AsSpan)
        {
            RemapOnCloning?.Invoke(new EcsWorldProxy(_world.Id), new EcsWorldProxy(source.WorldId), item);
            if (!_treeSparseSet.ContainsUnsafe(item))
                continue;

            ref var childTree = ref _treeSparseSet[item];
            if (_cloningInProgress.Contains(childTree.Parent))
                childTree.Parent = _cloningInProgress[childTree.Parent];
            if (_cloningInProgress.Contains(childTree.NextSibling))
                childTree.NextSibling = _cloningInProgress[childTree.NextSibling];
            if (_cloningInProgress.Contains(childTree.PreviousSibling))
                childTree.PreviousSibling = _cloningInProgress[childTree.PreviousSibling];
            if (_cloningInProgress.Contains(childTree.FirstChild))
                childTree.FirstChild = _cloningInProgress[childTree.FirstChild];
            if (_cloningInProgress.Contains(childTree.LastChild))
                childTree.LastChild = _cloningInProgress[childTree.LastChild];
            
            TreeCacheService.AddTreeItem(item, childTree.Parent);
        }

        _blockEvents = true;
        foreach (var item in _eventTriggers.AsSpan)
            _world.CloningService.SendEntityCloneEvents(item.Item1, item.Item2);
        _blockEvents = false;

        return newEntity;
    }

    public void AddChild(EcsEntity parent, EcsEntity child)
    {
        if (parent.Id == child.Id)
            return;
        
        TreeCacheService.RemoveTreeItem(parent.Id);
        TreeCacheService.RemoveTreeItem(child.Id);

        _blockEvents = true;
        Validate(parent, child);
        _blockEvents = false;

        if (IsDescendantOrSelf(parent, child))
            return;

        ref var parentTree = ref _treeSparseSet[parent.Id];
        ref var childTree = ref _treeSparseSet[child.Id];
        var lastChildId = parentTree.LastChild;
        HandleParentAdd(parent, child, ref parentTree, ref childTree);
        HandleAddChild(parent, child, ref parentTree, ref childTree, lastChildId);
        TreeParentChanged?.Invoke(parent.Id);
        TreeChildAdded?.Invoke(child.Id);
        
        TreeCacheService.AddTreeItem(parent.Id, parentTree.Parent);
        TreeCacheService.AddTreeItem(child.Id, childTree.Parent);
    }

    private bool IsDescendantOrSelf(EcsEntity possibleParent, EcsEntity child)
    {
        var current = possibleParent.Id;

        while (current > 0 && _treeSparseSet.ContainsUnsafe(current))
        {
            if (current == child.Id)
                return true;

            current = _treeSparseSet[current].Parent;
        }

        return false;
    }

    private void Validate(EcsEntity parent, EcsEntity child)
    {
        if (!parent.Has<EcsTreeComponent>())
            parent.AddComponent(new EcsTreeComponent());
        if (!child.Has<EcsTreeComponent>())
            child.AddComponent(new EcsTreeComponent());
    }

    private void HandleParentAdd(in EcsEntity parent, in EcsEntity child, ref EcsTreeComponent parentTree,
        ref EcsTreeComponent childTree)
    {
        if (childTree.Parent != parent.Id && _treeSparseSet.ContainsUnsafe(childTree.Parent))
            HandleParentRemove(parent, child, ref _treeSparseSet[childTree.Parent], ref childTree);

        if (parentTree.FirstChild == 0)
            parentTree.FirstChild = child.Id;

        parentTree.LastChild = child.Id;
    }

    private void HandleParentRemove(in EcsEntity parent, in EcsEntity child, ref EcsTreeComponent parentTree,
        ref EcsTreeComponent childTree)
    {
        if (parentTree.FirstChild == child.Id)
            parentTree.FirstChild = childTree.NextSibling;

        if (parentTree.LastChild == child.Id)
            parentTree.LastChild = childTree.PreviousSibling;
    }

    private void HandleAddChild(in EcsEntity parent, in EcsEntity child, ref EcsTreeComponent parentTree,
        ref EcsTreeComponent childTree, int lastChildId)
    {
        HandleRemoveChild(ref parentTree, ref childTree);
        childTree.Parent = parent.Id;
        childTree.PreviousSibling = lastChildId;
        childTree.NextSibling = 0;
        if (lastChildId > 0 && _treeSparseSet.ContainsUnsafe(lastChildId)) // ← guard!
        {
            ref var lastChild = ref _treeSparseSet[lastChildId];
            lastChild.NextSibling = child.Id;
        }
    }

    private void HandleRemoveChild(ref EcsTreeComponent parentTree,
        ref EcsTreeComponent childTree)
    {
        if (childTree.PreviousSibling > 0 && _treeSparseSet.ContainsUnsafe(childTree.PreviousSibling))
        {
            ref var previousSibling = ref _treeSparseSet[childTree.PreviousSibling];
            previousSibling.NextSibling = childTree.NextSibling;
        }

        if (childTree.NextSibling > 0 && _treeSparseSet.ContainsUnsafe(childTree.NextSibling))
        {
            ref var nextSibling = ref _treeSparseSet[childTree.NextSibling];
            nextSibling.PreviousSibling = childTree.PreviousSibling;
        }
    }

    public void Clear()
    {
        TreeCacheService.Clear();
    }

    public EcsTreeChildIterator GetChildren(EcsEntity entity)
    {
        if (!_treeSparseSet.ContainsUnsafe(entity.Id))
            return default;
        
        return new EcsTreeChildIterator(_treeSparseSet, _treeSparseSet[entity.Id].FirstChild);
    }

    public EcsTreeRecursiveChildIterator GetChildrenRecursive(EcsEntity entity)
    {
        if (!_treeSparseSet.ContainsUnsafe(entity.Id))
            return default;

        return new EcsTreeRecursiveChildIterator(_treeSparseSet, _treeSparseSet[entity.Id].FirstChild);
    }

    public void Dispose()
    {
        _treeSparseSet.OnComponentRemoved -= TreeSparseSetOnOnComponentRemoved;
        _cloningInProgress.Dispose();
        _toClone.Dispose();
        TreeCacheService.Dispose();
        _eventTriggers.Dispose();
    }
}

public static class EcsTreeExtensions
{
    public static EcsTreeChildIterator GetChildren(this EcsEntity entity)
        => entity.World.TreeService.GetChildren(entity);

    public static EcsTreeRecursiveChildIterator GetChildrenRecursive(this EcsEntity entity)
        => entity.World.TreeService.GetChildrenRecursive(entity);

    public static void AddChild(this EcsEntity parent, EcsEntity child)
        => parent.World.TreeService.AddChild(parent, child);

    public static void SetParent(this EcsEntity child, EcsEntity parent)
        => parent.World.TreeService.AddChild(parent, child);

    public static void RemoveRecursive(this EcsEntity entity)
        => entity.World.TreeService.RemoveRecursive(entity);

    public static void RemoveRecursiveJob(this EcsEntity entity)
        => entity.World.TreeService.RemoveRecursiveJob(entity);

    public static EcsEntity CloneRecursive(this EcsEntity source)
        => source.World.TreeService.CloneRecursive(source);

    public static void CloneRecursive(this EcsCommandBuffer buffer, EcsEntity source)
        => buffer.CustomAction(new CloneRecursivePack(source));

    public static void CloneRecursiveJob(this EcsEntity source)
        => source.World.CommandBuffer.CustomAction(new CloneRecursivePack(source));

    public static string DebugTreeInfo(this EcsEntity entity)
    {
        if (!entity.Has<EcsTreeComponent>())
            return $"Entity {entity.Id} has no tree component!";
        
        var sb = new StringBuilder();
        ref var main = ref entity.GetComponent<EcsTreeComponent>();
        sb.Append(
            $"0 {main.Parent}|{main.FirstChild}|{main.LastChild}  {main.PreviousSibling}|{main.NextSibling} | ");

        sb.AppendLine(entity.DebugInfo());
    
        var iterator = entity.GetChildrenRecursive();
        foreach (var child in iterator)
        {
            ref var currentEntity = ref entity.World.GetEntityById(child.Item1);
            ref var tree = ref currentEntity.GetComponent<EcsTreeComponent>();

            for (int i = 0; i < child.Item2; i++)
                sb.Append("├──");

            sb.Append(
                $"{child.Item2} {tree.Parent}|{tree.FirstChild}|{tree.LastChild}  {tree.PreviousSibling}|{tree.NextSibling} | ");
            var treeEntity = new EcsEntity(entity.World.Id, currentEntity.Id);

            sb.Append(currentEntity.GetName() + " | ");
            
            sb.AppendLine(treeEntity.DebugInfo());
        }
        return sb.ToString();
    }
}

public struct EcsTreeChildIterator
{
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private int _currentId;
    private int _nextId;

    public EcsTreeChildIterator(ComponentSparseSet<EcsTreeComponent> treeSparseSet, int firstChildId)
    {
        _treeSparseSet = treeSparseSet;
        _currentId = firstChildId;
        _nextId = firstChildId;
    }

    public int Current => _currentId;

    public bool MoveNext()
    {
        _currentId = _nextId;
        if (_currentId == 0 || !_treeSparseSet.ContainsUnsafe(_currentId))
            return false;

        _nextId = _treeSparseSet[_currentId].NextSibling;
        return true;
    }

    public EcsTreeChildIterator GetEnumerator() => this;
}

public struct EcsTreeRecursiveChildIterator
{
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private int _currentId;
    private int _nextId;
    private readonly int _firstChildId;
    private int _depth = 1;
    private int _depthMutate = 0;

    public EcsTreeRecursiveChildIterator(ComponentSparseSet<EcsTreeComponent> treeSparseSet, int firstChildId)
    {
        _treeSparseSet = treeSparseSet;
        _currentId = firstChildId;
        _nextId = firstChildId;
        _firstChildId = firstChildId;
    }

    public (int, int) Current => (_currentId, _depth);

    public bool MoveNext()
    {
        _depth += _depthMutate;
        _depthMutate = 0;
        _currentId = _nextId;
        if (_currentId == 0 || !_treeSparseSet.ContainsUnsafe(_currentId))
            return false;
        ref var treeData = ref _treeSparseSet[_currentId];

        if (treeData.FirstChild != 0)
        {
            _nextId = treeData.FirstChild;
            _depthMutate = 1;
            return true;
        }

        if (treeData.NextSibling == 0 && _depth > 1)
        {
            var next = treeData.Parent;
            _nextId = 0;
            while (_depth + _depthMutate > 1 && _nextId == 0)
            {
                ref var subTreeData = ref _treeSparseSet[next];
                _nextId = subTreeData.NextSibling;
                next = subTreeData.Parent;
                _depthMutate--;
            }

            return true;
        }

        _nextId = treeData.NextSibling;
        return true;
    }

    public EcsTreeRecursiveChildIterator GetEnumerator() => this;
}

public struct CloneRecursivePack : IComponentPack
{
    private readonly EcsEntity _source;

    public CloneRecursivePack(EcsEntity source)
    {
        _source = source;
    }

    public void Place(EcsWorld world)
    {
        _source.World.TreeService.CloneRecursive(_source);
    }
}

public struct EcsWorldProxy
{
    private readonly byte _worldId;
    public EcsWorld World => EcsWorldRegistry.Get(_worldId)!;

    public EcsWorldProxy(byte worldId)
    {
        _worldId = worldId;
    }
}