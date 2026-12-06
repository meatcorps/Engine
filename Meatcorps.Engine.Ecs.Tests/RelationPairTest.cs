using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class RelationPairTest
{
    [TestMethod]
    public void Test_RelationDataSet_Groups()
    {
        using var world = EcsWorld.CreateOrGet(1);
        using var data = new RelationDataSet(world);
        
        for (int i = 1; i <= 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                data.Add(new RelationPair(i, j, j + 10));
            }
        }
        
        // To test duplicates
        for (int i = 1; i <= 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                data.Add(new RelationPair(i, j, j + 10));
            }
        }
        
        data.Add(new RelationPair(9, 110, 100));
        data.Index();
        
        data.Contains(9, 110, 100).ShouldBe(true);
        
        data[5].Length.ShouldBe(10);
    }
    
    [TestMethod]
    public void Test_RelationDataSet_RemoveExactTest()
    {
        using var world = EcsWorld.CreateOrGet(1);
        using var data = new RelationDataSet(world);
        
        for (int i = 0; i <= 10; i++)
        {
            data.Add(new RelationPair(1, 1, i));
        }
        

        data.Remove(new RelationPair(1, 1, 5));

        data.Index();
        
        foreach (var item in data[1])
        {
            Console.WriteLine(item);
        }
        
        data.Contains(1, 1, 5).ShouldBe(false);
        data[1].Length.ShouldBe(9);
    }
    
    [TestMethod]
    public void Test_RelationDataSet_RemoveTest()
    {
        using var world = EcsWorld.CreateOrGet(1);
        using var data = new RelationDataSet(world);
        
        for (int i = 0; i <= 10; i++)
        {
            data.Add(new RelationPair(1, 1, i));
        }

        data.Remove(1, 1);
        
        data.Index();

        foreach (var item in data[1])
        {
            Console.WriteLine(item);
        }
        
        data.Contains(1, 0, 5).ShouldBe(false);
        data[1].Length.ShouldBe(9);
    }

    [TestMethod]
    public void Test_AllGroups()
    {
        using var world = EcsWorld.CreateOrGet(1);
        using var data = new RelationDataSet(world);
        
        for (int i = 1; i <= 10; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                data.Add(new RelationPair(i, j, j + 10));
            }
        }

        var count = 0;
        
        foreach (var group in data.AllGroups())
        {
            count++;
            Console.WriteLine(group);
        }
        
        count.ShouldBe(10);
    }
}