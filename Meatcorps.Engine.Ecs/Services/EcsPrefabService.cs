using System.Numerics;
using Meatcorps.Engine.Core.Data;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Data.Collections;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsPrefabService : IEcsService, IDisposable
{
    public readonly EcsWorld World;
    private readonly Dictionary<string, EcsEntity> _prefabCache;
    private readonly ComponentSparseSet<EcsPrefabComponent> _prefabSparseSet;
    public static EcsPrefabService? Instance { get; private set; }

    public event Action<int>? OnPrefabSpawned;

    public bool Revalidate { get; set; }

    public EcsPrefabService(EcsWorld world)
    {
        World = world;
        Instance = this;
        _prefabCache = new Dictionary<string, EcsEntity>();
        
        var type = EcsComponentRegistry.GetOrRegisterComponentType<EcsPrefabComponent>();
        World.Registry.Register<EcsPrefabComponent>(type);
        _prefabSparseSet = World.Registry.Get<EcsPrefabComponent>(type);
        
        _prefabSparseSet.OnComponentAdded += OnPrefabAdded;
        _prefabSparseSet.OnComponentRemoved += OnPrefabRemoved;
    }

    public void Rename(string oldName, ref string newName)
    {
        if (!_prefabCache.TryGetValue(oldName, out var entity))
            return;

        if (_prefabCache.ContainsKey(newName))
            newName += "_";
        
        entity.GetComponent<EcsPrefabComponent>().Name = newName;
        _prefabCache[newName] = entity;
        _prefabCache.Remove(oldName);
    }

    public void Update()
    {
        World.CycleService.PreUpdate(0);
        World.CycleService.Update(0);
        World.CycleService.LateUpdate(0);

        if (Revalidate)
        {
            Revalidate = false;
            
            _prefabCache.Clear();

            foreach (var entity in _prefabSparseSet.EntitySet)
            {
                ref var prefab = ref _prefabSparseSet[entity];
                _prefabCache[prefab.Name] = new EcsEntity(World.Id, entity);
            }
        }
    }

    private void OnPrefabAdded(int entityId, EcsComponentType type)
    {
        ref var prefab = ref _prefabSparseSet[entityId];

        var count = 0;
        var originalName = prefab.Name;
        while (_prefabCache.ContainsKey(prefab.Name))
            prefab.Name = $"{originalName} ({count++})";
        
        _prefabCache[prefab.Name] = World.Registry.Entities[entityId];
    }

    private void OnPrefabRemoved(int entityId, EcsComponentType type)
    {
        ref var prefab = ref _prefabSparseSet[entityId];
        _prefabCache.Remove(prefab.Name);
    }

    public EcsEntity Get(string name)
        => _prefabCache.GetValueOrDefault(name);

    public EcsEntity Instantiate(string name, EcsWorld targetWorld, Vector2? position = null)
    {
        var prefab = Get(name);
        if (!prefab.IsAlive) 
            return default;

        if (position is not null && prefab.Has<EcsTransformComponent>())
        {
            ref var transform = ref prefab.GetComponent<EcsTransformComponent>();
            var oldPosition = transform.Position;
            transform.Position = position.Value;
            var result1 = targetWorld.TreeService.CloneRecursive(prefab);
            transform.Position = oldPosition;
            OnPrefabSpawned?.Invoke(result1.Id);  
            return result1;
        }
        
        var result2 =  targetWorld.TreeService.CloneRecursive(prefab);
        OnPrefabSpawned?.Invoke(result2.Id);
        return result2;
    }
    
    public void Dispose()
    {
        _prefabSparseSet.OnComponentAdded -= OnPrefabAdded;
        _prefabSparseSet.OnComponentRemoved -= OnPrefabRemoved;
    }
}

public static class EcsPrefabServiceExtensions
{
    public static EcsWorld WithPrefabs(this EcsWorld world)
    {
        world.RegisterService(new EcsPrefabService(world));
        return world;
    }

    public static EcsEntity InstantiatePrefab(this EcsWorld world, string name, Vector2? position = null)
    {
        return EcsPrefabService.Instance?.Instantiate(name, world, position) ?? default;
    }

    public static void InstantiatePrefabJob<TSetup>(this EcsWorld world, string name, TSetup? setup = null, Vector2? position = null) where TSetup : struct, IEcsPrefabSetup
    {
        world.CommandBuffer.CustomAction(new EcsPrefabPack<TSetup>(name, position, setup));
    }
    
    public static void InstantiatePrefabJob(this EcsWorld world, string name, Vector2? position = null)
    {
        world.CommandBuffer.CustomAction(new EcsPrefabPack<EcsPrefabNullSetup>(name, position));
    }

    public static void CreatePrefab(this EcsWorld world, EcsEntity entity, string name, string group, RectF icon)
    {
        if (EcsPrefabService.Instance?.Get(name).IsAlive ?? false) 
            return;
        entity = EcsPrefabService.Instance!.World.TreeService.CloneRecursive(entity);
        entity.AddComponent(new EcsPrefabComponent
        {
            Name = name,
            Group = group,
            Icon = icon
        });
    }
}

public struct EcsPrefabPack<TSetup> : IComponentPack where TSetup : struct, IEcsPrefabSetup
{
    private string _name;
    private Vector2? _position;
    private TSetup? _setup;
    
    public EcsPrefabPack(string name, Vector2? position = null, TSetup? setup = null)
    {
        _name = name;
        _position = position;
        _setup = setup;
    }
    
    public void Place(EcsWorld world)
    {
        if (EcsPrefabService.Instance is null)
            return;
        var entity = EcsPrefabService.Instance.Instantiate(_name, world, _position);
        _setup?.OnSpawned(entity);
    }
}

public struct EcsPrefabNullSetup: IEcsPrefabSetup
{
    public void OnSpawned(EcsEntity entity) { }
}

public interface IEcsPrefabSetup
{
    void OnSpawned(EcsEntity entity);
}