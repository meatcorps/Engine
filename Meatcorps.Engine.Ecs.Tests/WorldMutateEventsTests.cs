using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Components.ValueMutator;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class WorldMutateEventsTests
{
    [TestMethod]
    public void Test_WorldMutateEvents()
    {
     
        // Arrange
        using var prefabWorld = EcsWorld.CreateOrGet(2)
            .WithPrefabs();
        using var world = EcsWorld.CreateOrGet(1);
        
        var valueMutatorService = new EcsValueMutatorService(world);
        world.RegisterService(valueMutatorService);

        var mainEntity = prefabWorld.CreateEntity(new ValueMutatorOwner());
        
        mainEntity.AddChild(prefabWorld.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Flat, 10, 1 << 2 | 1 << 3)));
        var childEntity = prefabWorld.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Multiplicative, 10, 1 << 3));
        mainEntity.AddChild(childEntity);
        mainEntity.AddChild(prefabWorld.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Flat, 10, 1 << 2)));
        mainEntity.AddRelationsDirectedPair(childEntity, new TestStruct());
        mainEntity.AddComponent(new EcsPrefabComponent
        {
            Group = "Default",
            Name = "Test"
        });
        EcsPrefabService.Instance!.Update();

        var addComponentEvents = 0;
        var addComponentGlobalEvents = 0;
        var addEntitiesEvents = 0;

        world.Registry.OnComponentAdded += (entity, component) =>
        {
            addComponentGlobalEvents++;
            Console.WriteLine($"Component added globally: {entity} {component.Type.Name}");
        };
        
        world.Registry.Get<ValueMutatorComponent>(EcsComponentRegistry.GetComponentUnsafe<ValueMutatorComponent>()).OnComponentAdded += (entity, component) =>
        {
            addComponentEvents++;
            Console.WriteLine($"Component added: {entity} {component.Type.Name}");
        };
        
        world.Registry.OnEntityAdded += (entity) =>
        {
            addEntitiesEvents++;
            Console.WriteLine($"Entity added: {entity}");
        };
        
        // Act 
        world.InstantiatePrefab("Test");
        world.CycleService.PreUpdate(0);
        
        // Assert
        addEntitiesEvents.ShouldBe(4);
        addComponentEvents.ShouldBe(3);
        addComponentGlobalEvents.ShouldBe(11);
    }
}