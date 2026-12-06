using Meatcorps.Engine.Core.Extensions;
using Meatcorps.Engine.Ecs.Components.ValueMutator;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class ValueMutatorTests
{
    
    [TestMethod]
    public void Test_ValueMutator()
    {
        // Arrange
        using var world = EcsWorld.CreateOrGet(1);
        
        var valueMutatorService = new EcsValueMutatorService(world);
        world.RegisterService(valueMutatorService);

        var mainEntity = world.CreateEntity(new ValueMutatorOwner());
        
        mainEntity.AddChild(world.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Flat, 10, 1 << 2 | 1 << 3)));
        var childEntity = world.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Multiplicative, 10, 1 << 3));
        mainEntity.AddChild(childEntity);
        mainEntity.AddChild(world.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Flat, 10, 1 << 2)));
            
        world.CycleService.PreUpdate(0);
        
        // Act and Assert
        valueMutatorService.GetValue(5, mainEntity, 1 << 2).EqualsSafe(25).ShouldBeTrue();
        valueMutatorService.GetValue(5, mainEntity, 1 << 3).EqualsSafe(150).ShouldBeTrue();
        
        // Arrange
        childEntity.Remove();
        world.CycleService.PreUpdate(0);
        
        // Act and Assert
        valueMutatorService.GetValue(5, mainEntity, 1 << 3).EqualsSafe(15).ShouldBeTrue();
    }
    
    [TestMethod]
    public void Test_ValueMutatorWithCloning()
    {
        // Arrange
        using var world = EcsWorld.CreateOrGet(1);
        
        var valueMutatorService = new EcsValueMutatorService(world);
        world.RegisterService(valueMutatorService);

        var mainEntity = world.CreateEntity(new ValueMutatorOwner());
        
        mainEntity.AddChild(world.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Flat, 10, 1 << 2 | 1 << 3)));
        var childEntity = world.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Multiplicative, 10, 1 << 3));
        mainEntity.AddChild(childEntity);
        mainEntity.AddChild(world.CreateEntity(new ValueMutatorComponent(ValueMutatorType.Flat, 10, 1 << 2)));
            
        world.CycleService.PreUpdate(0);
  
        // Act 
        var newEntity = mainEntity.CloneRecursive();
        world.CycleService.PreUpdate(0);
        
        valueMutatorService.GetValue(5, newEntity, 1 << 2).EqualsSafe(25).ShouldBeTrue();
        valueMutatorService.GetValue(5, newEntity, 1 << 3).EqualsSafe(150).ShouldBeTrue();
        
    }
}