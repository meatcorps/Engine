using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Jobs;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsWorld: IDisposable
{
    public byte Id { get; private set; }
    public EcsRegistry Registry { get; private set; }
    public EcsCloningService CloningService { get; private set; }
    public EcsCommandBuffer CommandBuffer { get; private set; }
    public EcsTreeService TreeService { get; private set; }
    public EcsCycleService CycleService { get; }
    public EcsEventService? EventService { get; private set; }
    public EcsRelationShips Relations { get; private set; }
    public JobScheduler? JobScheduler { get; set; }
    public EcsRootService? RootService { get; private set; }
    public EcsInventoryService? InventoryService { get; private set; }
    
    public EcsUniqueEntityService? UniqueEntityService { get; private set; }
    
    private List<IDisposable> _disposables { get; } = new ();

    public event Action? OnClear;
    
    private int _initialSize;
    
    private bool _disposed = false;

    public static EcsWorld CreateOrGet(byte id, int initialSize = 100000)
    {
        return EcsWorldRegistry.Get(id) ?? EcsWorldRegistry.Register(new EcsWorld(id, initialSize));
    }
    
    private EcsWorld(byte id, int initialSize = 100000)
    {
        Id = id;
        _initialSize = initialSize;
        Registry = new EcsRegistry(_initialSize);
        CommandBuffer = new EcsCommandBuffer(this);
        CycleService = new EcsCycleService(this);
        CloningService = new EcsCloningService(this);
        TreeService = new EcsTreeService(this);
        Relations = new EcsRelationShips(this);
    }

    public void EnableEventService()
    {
        EventService ??= new EcsEventService(this);
    }

    public T RegisterService<T>(T instance) where T : class, IEcsService
    {
        if (instance is IDisposable disposable)
            _disposables.Add(disposable);
        
        if (instance is IEcsCycleLoop cycleLoop)
            CycleService.Register(cycleLoop);
            
        if (instance is EcsRootService rootService)
            RootService = rootService;
        
        if (instance is EcsUniqueEntityService uniqueEntityService)
            UniqueEntityService = uniqueEntityService;
        
        if (instance is IEcsInitialize initialize)
            initialize.Initialize(this);

        if (instance is EcsInventoryService inventoryService)
        {
            InventoryService = inventoryService;
        }
        
        return instance;
    }


    public T1 GetComponentOrDefault<T1>(EcsEntity entity) where T1 : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        
        if (!Registry.Has(entity.Id, type))
            return default;
        
        return Registry.Get<T1>(type)[entity.Id];
    }
    
    public T1 GetComponentOrDefault<T1>(ref EcsEntity entity) where T1 : struct
    {
        var type = EcsComponentRegistry.GetOrRegisterComponentType<T1>();
        
        if (!Registry.Has(entity.Id, type))
            return default;
        
        return Registry.Get<T1>(type)[entity.Id];
    }

    public EcsEntity RemoveEntity(EcsEntity entity)
    {
        Registry.Remove(entity.Id);
        return entity;
    }

    public void Clear()
    {
        OnClear?.Invoke();
        CommandBuffer.Flush();
        Registry.Clear();
        Registry.Cleanup();
        TreeService.Clear();
        Relations.Clear();
        UniqueEntityService?.Clear();
    }
    
    public ref EcsEntity GetEntityById(int id) => ref Registry.Entities[id];
    
    public void Dispose()
    {
        if (_disposed)
            return;
        
        Clear();
        
        EcsWorldRegistry.Unregister((byte) Id);
        Registry.Dispose();
        CommandBuffer.Dispose();
        TreeService.Dispose();
        EventService?.Dispose();
        Relations.Dispose();

        foreach (var disposable in _disposables)
            disposable.Dispose();
        _disposables.Clear();
        
        _disposed = true;
    }
}

public static class EcsWorldRegistry
{
    private static readonly EcsWorld?[] _worlds = new EcsWorld[16];
    
    internal static EcsWorld Register(EcsWorld world)
    {
        _worlds[world.Id] = world; 
        return world;
    }

    internal static void Unregister(byte id)
    {
        _worlds[id] = null;
    }
    
    public static EcsWorld? Get(byte worldId)
        => _worlds[worldId];
}