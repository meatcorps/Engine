using System.Runtime.CompilerServices;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data;

public class RelationDataSet: IDisposable
{
    private readonly HashSet<RelationPair>?[] _groups = new HashSet<RelationPair>?[512];
    private readonly FastUnorderedList<RelationPair>?[] _groupIterate = new FastUnorderedList<RelationPair>?[512];
    private LargeBits _dirtyGroups;
    public EcsWorld World { get; set; }
    
    public RelationDataSet(EcsWorld world)
    {
        _dirtyGroups = new LargeBits();
        World = world;
    }
    
    public void Add(RelationPair pair)
    {
        if (pair.Entity1 == pair.Entity2)
            return;
        if (_groups[pair.Group] == null)
            _groups[pair.Group] = new HashSet<RelationPair>(10000);
        
        _groups[pair.Group]!.Add(pair);
        _dirtyGroups.Set(pair.Group);
    }

    public void Remove(int group, int entity)
    {
        if (_groups[group] == null)
            return;
        
        _dirtyGroups.Set(group);
        RelationPair found = default;
        
        foreach (var item in _groups[group]!)
        {
            if (item.Entity1 == entity || item.Entity2 == entity)
            {
                found = item;
                break;
            }
        }
        Remove(found);
    }
    
    public bool Remove(RelationPair pair)
    {
        var list = _groups[pair.Group];
        if (list is null)
            return false;

        list.Remove(pair);
        _dirtyGroups.Set(pair.Group);
        return true;
    }
    
    public ReadOnlySpan<RelationPair> this[int group]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if (_groupIterate[group] == null)
                return default;
            return _groupIterate[group]!.AsSpan;
        }
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Has(int group) => _groups[group] != null;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(int group, int entity1, int entity2)
    {
        return Contains(new RelationPair(group, entity1, entity2));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Contains(in RelationPair pair)
    {
        var group = _groups[pair.Group];
        if (group == null)
            return false;
        return group.Contains(pair);
    }

    public void Clear()
    {
        for (var i = 0; i < _groups.Length; i++)
        {
            if (_groups[i] != null)
            {
                _groups[i]!.Clear();
                _groups[i] = null;
            }

            if (_groupIterate[i] != null)
            {
                _groupIterate[i]!.Clear();
                _groupIterate[i] = null;
            }
        }
    }

    public void Index()
    {
        _dirtyGroups.GetAllFlags(group =>
        {
            var list = _groupIterate[group];
            if (list == null)
            {
                list = new FastUnorderedList<RelationPair>(256, true);
                _groupIterate[group] = list;
            }
                
            
            list.Clear();
            foreach (var item in _groups[group])
                list.Add(item);
            
        });
        
        _dirtyGroups.Clear();
    }
    
    public AllRelationIterator AllGroups() => new(_groups);

    public void Dispose()
    {
        foreach (var list in _groupIterate)
        {
            if (list == null)
                continue;
            
            list.Dispose();
        }
    }
}

public readonly struct RelationPair : IEquatable<RelationPair>
{
    public readonly int Group;
    public readonly int Entity1;
    public readonly int Entity2;
    private readonly int _hash;

    public RelationPair(int group, int entity1, int entity2, bool normalize = true)
    {
        Group = group;

        if (normalize)
        {
            if (entity1 < entity2)
            {
                Entity1 = entity1;
                Entity2 = entity2;
            }
            else
            {
                Entity1 = entity2;
                Entity2 = entity1;
            }
        }
        else
        {
            Entity1 = entity1;
            Entity2 = entity2;
        }

        _hash = HashCode.Combine(group, Entity1, Entity2);
    }

    public bool Equals(RelationPair other)
    {
        return Group == other.Group && Entity1 == other.Entity1 && Entity2 == other.Entity2;
    }

    public override bool Equals(object? obj)
    {
        return obj is RelationPair other && Equals(other);
    }

    public override int GetHashCode()
    {
        return _hash;
    }

    public override string ToString()
    {
        return $"RelationPair({Group}, {Entity1}, {Entity2})";
    }

    public static RelationPair CreateDirectedPair(EcsComponentType type, EcsEntity entity1, EcsEntity entity2)
    {
        return new RelationPair(type.Index, entity1.Id, entity2.Id, false);
    }

    public static RelationPair CreateUndirectedPair(EcsComponentType type, EcsEntity entity1, EcsEntity entity2)
    {
        return new RelationPair(type.Index, entity1.Id, entity2.Id, true);
    }

    public static RelationPair CreateDirectedPair<T>(EcsEntity entity1, EcsEntity entity2) where T : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        return new RelationPair(type.Index, entity1.Id, entity2.Id, false);
    }

    public static RelationPair CreateUndirectedPair<T>(EcsEntity entity1, EcsEntity entity2) where T : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T>();
        return new RelationPair(type.Index, entity1.Id, entity2.Id, true);
    }
}


public struct AllRelationIterator
{
    private readonly HashSet<RelationPair>?[] _groups;
    private int _currentId;

    public AllRelationIterator(HashSet<RelationPair>?[] groups)
    {
        _groups = groups;
        _currentId = 0;
    }

    public int Current => _currentId - 1;

    public bool MoveNext()
    {
        if (_currentId == 512)
            return false;
        
        while (_groups[_currentId] == null)
        {
            _currentId++;
        }

        _currentId++;
        return true;
    }
    
    public AllRelationIterator GetEnumerator() => this;
}