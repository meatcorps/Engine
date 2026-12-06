using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class EntityListTests
{
    [TestMethod]
    public void Test_EntityList()
    {
        // Arrange
        using var world = EcsWorld.CreateOrGet(1);
        using var list = new EntityList(world, 10);
        for (int i = 0; i < 100; i++)
        {
            world.CreateEntity(new TestStruct());
        }
        
        // Act
        for (int i = 0; i < 20; i++)
        {
            for (int j = 1; j < 10; j++)
            {
                list.AddUnsafe(i);
            }
        }
        
        // Assert
        list.AsSpan.Length.ShouldBe(20);
        
        // Act
        list.Remove(10);
        
        // Assert
        list.ContainsUnsafe(10).ShouldBe(false);
        list.AsSpan.Length.ShouldBe(19);
        
        // Act
        list.Clear();
        
        // Assert
        list.AsSpan.Length.ShouldBe(0);

        for (int i = 0; i < 100; i++)
        {
            list.ContainsUnsafe(i).ShouldBe(false);
        }
    }
    
}