using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;

namespace Meatcorps.Engine.Ecs.Services;

public sealed class EcsUniqueEntityService: IEcsService, IDisposable
{
    private readonly ComponentSparseSet<EcsUniqueComponent> _uniqueSparseSet;
    private Dictionary<string, int> _uniqueEntities = new Dictionary<string, int>();
    private readonly EcsTreeService _treeService;
    private readonly EcsWorld _world;
    private bool _disposed;

    public EcsUniqueEntityService(EcsWorld world)
    {
        _world = world;
        _treeService = world.TreeService;
        _uniqueSparseSet = world.GetSparseSet<EcsUniqueComponent>();
        _uniqueSparseSet.OnComponentAdded += OnComponentAdded;
        _uniqueSparseSet.OnComponentRemoved += OnComponentRemoved;
    }

    public EcsEntity GetEntity(string name)
    {
        return _uniqueEntities.TryGetValue(name, out var id) 
            ? new EcsEntity(_world.Id, id) 
            : default;
    }

    private void OnComponentAdded(int entityId, EcsComponentType arg2)
    {
        ref var component = ref _uniqueSparseSet[entityId];

        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (component.Name is null)
            return;

        if (_uniqueEntities.TryGetValue(component.Name, out var id))
        {
            if (id == entityId)
                return;
            _treeService.RemoveRecursiveJob(new EcsEntity(_world.Id, id));
        }

        _uniqueEntities[component.Name] = entityId;
    }

    private void OnComponentRemoved(int entityId, EcsComponentType arg2)
    {
        if (!_uniqueSparseSet.ContainsUnsafe(entityId))
            return;
        ref var component = ref _uniqueSparseSet[entityId];
        
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (component.Name is null)
            return;
        
        if (_uniqueEntities.TryGetValue(component.Name, out var id) && id == entityId)
            _uniqueEntities.Remove(component.Name);
    }

    public void Clear()
    {
        _uniqueEntities.Clear();
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _uniqueSparseSet.OnComponentAdded -= OnComponentAdded;
        _uniqueSparseSet.OnComponentRemoved -= OnComponentRemoved;
        _disposed = true;
    }
}

public static class EcsUniqueEntityServiceExtensions
{
    public static EcsUniqueEntityService WithUniqueService(this EcsWorld world)
    {
        return world.RegisterService(new EcsUniqueEntityService(world));
    }
}