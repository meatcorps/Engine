using System.Runtime.CompilerServices;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;

namespace Meatcorps.Engine.Ecs.Services;

public sealed class EcsRootService: IEcsService, IDisposable
{
    private readonly EcsWorld _world;
    private readonly SparseSet _rootEntities;
    private readonly ComponentSparseSet<EcsTreeComponent> _treeSparseSet;
    private bool _disposed;
    
    public ReadOnlySpan<int> Roots
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _rootEntities.AsSpan;
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsRoot(EcsEntity entity) => _rootEntities.Contains(entity.Id);
    
    public EcsRootService(EcsWorld world)
    {
        world.TreeService.TreeParentChanged += TreeServiceOnTreeParentChanged;
        world.TreeService.TreeChildAdded += TreeServiceOnTreeParentChanged;
        world.Registry.OnEntityAdded += RegistryOnEntityAdded;
        world.Registry.OnEntityRemoved += RegistryOnEntityRemoved;
        var type = EcsComponentRegistry.GetOrRegisterComponentType<EcsTreeComponent>();
        _treeSparseSet = world.Registry.Get<EcsTreeComponent>(type);
        _rootEntities = new SparseSet(world.Registry.InitialSize);
        _world = world;
    }

    private void RegistryOnEntityRemoved(int obj)
    {
        _rootEntities.Remove(obj);
    }

    private void RegistryOnEntityAdded(int obj)
    {
        if (_treeSparseSet.ContainsUnsafe(obj) && _treeSparseSet[obj].Parent > 0)
            return;
        
        _rootEntities.Add(obj, obj);    
    }

    private void TreeServiceOnTreeParentChanged(int entity)
    {
        if (_treeSparseSet.ContainsUnsafe(entity) && _treeSparseSet[entity].Parent > 0)
            _rootEntities.Remove(entity);   
        else if (!_rootEntities.Contains(entity))
            _rootEntities.Add(entity);    
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        
        _rootEntities.Dispose();
        _treeSparseSet.Dispose();
        _world.TreeService.TreeParentChanged -= TreeServiceOnTreeParentChanged;
        _world.Registry.OnEntityAdded -= RegistryOnEntityAdded;
        _world.Registry.OnEntityRemoved -= RegistryOnEntityRemoved;
        _disposed = true;
    }
}

public static class EcsRootServiceExtensions
{
    public static EcsRootService WithRootService(this EcsWorld world)
    {
        return world.RegisterService(new EcsRootService(world));
    }
}