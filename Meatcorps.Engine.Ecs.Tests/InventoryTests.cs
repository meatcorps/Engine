using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class InventoryTests
{
    [TestMethod]
    public void Test_InventorySameWorld()
    {
        // Arrange / Act
        using var world = EcsWorld.CreateOrGet(1);
        
        world.RegisterService(new EcsInventoryService(world));
        var mainGroup = world.CreateEntity(new EcsNameComponent("Main"));
        
        var inventoryGroup1 = world.CreateEntity(new EcsInventoryGroup(1, 1 << 2, 0));
        var inventoryGroup2 = world.CreateEntity(new EcsInventoryGroup(2, 1 << 1, 0), new EcsInventorySlot(2));

        mainGroup.AddChild(inventoryGroup1);
        mainGroup.AddChild(inventoryGroup2);
        
        // Act
        var result1 = world.InventoryService!.GetInventoryGroup(ref mainGroup, 1, out var inventoryGroup1_result);
        var result2 = world.InventoryService.GetInventoryGroupSlot(ref mainGroup, 2, 2, out var inventoryGroup2_result);
        
        // Assert
        result1.ShouldBeTrue();
        result2.ShouldBeTrue();
        inventoryGroup1_result.Id.ShouldBe(inventoryGroup1.Id);
        inventoryGroup2_result.Id.ShouldBe(inventoryGroup2.Id);
        
        // Arrange
        var inventoryEntities = new List<EcsEntity>();
        
        for (int i = 0; i < 10; i++)
        {
            var entity = world.CreateEntity(
                new EcsInventoryItem(i, 1 << 2 | 1 << 1),
                new EcsNameComponent("Test" + i));
            inventoryGroup1.AddChild(entity);
            inventoryEntities.Add(entity);
        }

        // Act
        world.InventoryService!.MoveInventoryItem(inventoryEntities[0], inventoryGroup2);
        
        // Assert
        Console.WriteLine("MOVE--------- Inventory1: -----------------");
        Console.WriteLine(inventoryGroup1.DebugTreeInfo());
        Console.WriteLine("------------- Inventory2: -----------------");
        Console.WriteLine(inventoryGroup2.DebugTreeInfo());

        world.InventoryService.GetInventoryItemOne(ref inventoryGroup1, 1 << 2, out var _).ShouldBe(true);
        world.InventoryService.GetGroupCount(inventoryGroup1).ShouldBe(9);
        world.InventoryService.GetGroupCount(inventoryGroup2).ShouldBe(1);
        
        // Act
        world.InventoryService.SwapInventoryItems(inventoryEntities[0], inventoryEntities[1]);
        
        // Assert
        Console.WriteLine("SWAP--------- Inventory1: -----------------");
        Console.WriteLine(inventoryGroup1.DebugTreeInfo());
        Console.WriteLine("------------- Inventory2: -----------------");
        Console.WriteLine(inventoryGroup2.DebugTreeInfo());
        
        world.InventoryService.HasInventoryItem(inventoryGroup2, 1).ShouldBeTrue();
        
        
        // Act
        world.InventoryService.AddInventoryItem(inventoryGroup2, inventoryEntities[0]);
        
        // Assert
        Console.WriteLine("ADD---------- Inventory1: -----------------");
        Console.WriteLine(inventoryGroup1.DebugTreeInfo());
        Console.WriteLine("------------- Inventory2: -----------------");
        Console.WriteLine(inventoryGroup2.DebugTreeInfo());
        
        
        world.InventoryService.GetGroupCount(inventoryGroup1).ShouldBe(9);
        world.InventoryService.GetGroupCount(inventoryGroup2).ShouldBe(2);
        
        // Act
        world.InventoryService.RemoveInventoryItem(inventoryEntities[4]);
        
        // Assert
        world.InventoryService.GetGroupCount(inventoryGroup1).ShouldBe(8);
        world.InventoryService.HasInventoryItem(inventoryGroup1, 4).ShouldBeFalse();
    }
    
    [TestMethod]
    public void Test_InventoryDifferentWorld()
    {
        using var world = EcsWorld.CreateOrGet(1);
        using var world2 = EcsWorld.CreateOrGet(2);
        
        world.RegisterService(new EcsInventoryService(world));
        world2.RegisterService(new EcsInventoryService(world2));
        
        var inventoryGroup1 = world.CreateEntity(new EcsInventoryGroup(1, 1 << 2, 0));
        var inventoryGroup2 = world2.CreateEntity(new EcsInventoryGroup(2, 1 << 1, 0), new EcsInventorySlot(2));
        
        // Arrange
        var inventoryEntities = new List<EcsEntity>();
        
        for (int i = 0; i < 10; i++)
        {
            var entity = world.CreateEntity(
                new EcsInventoryItem(i, 1 << 2 | 1 << 1),
                new EcsNameComponent("Test" + i));
            inventoryGroup1.AddChild(entity);
            inventoryEntities.Add(entity);
        }
        
        // Act
        world.InventoryService.AddInventoryItem(inventoryGroup2, inventoryEntities[0]);
        
        // Assert
        world.InventoryService.GetGroupCount(inventoryGroup1).ShouldBe(10);
        world2.InventoryService.GetGroupCount(inventoryGroup2).ShouldBe(1);
    }
}