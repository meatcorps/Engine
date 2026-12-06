using Meatcorps.Engine.Core.Extensions;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Components.ValueMutator;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class PrefabTests
{
    [TestMethod]
    public void Test_Prefab()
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
        
        // Act 
        var newEntity = world.InstantiatePrefab("Test");
        world.CycleService.PreUpdate(0);

        Console.WriteLine("Prefabs:");
        foreach (var entityid in prefabWorld.Registry.Entities.EntitySet)
        {
            var entity = prefabWorld.GetEntityById(entityid);
            Console.WriteLine(entity.DebugInfo());
        }

        Console.WriteLine(mainEntity.DebugTreeInfo());
        
        Console.WriteLine("World:");
        foreach (var entityid in world.Registry.Entities.EntitySet)
        {
            var entity = world.GetEntityById(entityid);
            Console.WriteLine(entity.DebugInfo());
        }
        Console.WriteLine(newEntity.DebugTreeInfo());
        
        valueMutatorService.GetValue(5, newEntity, 1 << 2).EqualsSafe(25).ShouldBeTrue();
        valueMutatorService.GetValue(5, newEntity, 1 << 3).EqualsSafe(150).ShouldBeTrue();   
        world.GetRelations<TestStruct>().Length.ShouldBe(1);
    }
}