using System.Diagnostics;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class EcsQueryTests
{
    private EcsWorld _world;
    private EcsRegistry _registry => _world.Registry;
    private EcsComponentType _type1;
    private EcsComponentType _type2;
    private EcsComponentType _type3;
    
    [TestInitialize]
    public void Initialize()
    {
        //EcsComponentRegistry.Clear();
        _world = EcsWorld.CreateOrGet(1, 128);
        _type1 = EcsComponentRegistry.GetOrRegisterComponentType<UnitTestComponent1>();
        _type2 = EcsComponentRegistry.GetOrRegisterComponentType<UnitTestComponent2>();
        _type3 = EcsComponentRegistry.GetOrRegisterComponentType<UnitTestComponent3>();
        //_registry.Register<UnitTestComponent1>(_type1);
        //_registry.Register<UnitTestComponent2>(_type2);
        //_registry.Register<UnitTestComponent3>(_type3);
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        _world.Dispose();
    }
    
    [TestMethod]
    public void EmptySparseSetShouldNotThrow()
    {
        //Arrange
        var query = new EcsQuery<UnitTestComponent1, UnitTestComponent2>(_world);
        
        //Act //Assert
        query.Query((ref entity, ref item1, ref item2) =>
        {
            item1.Data = item2.Data;
        });
    }
    
    [TestMethod]
    public void SparseSetShouldPromiseTheRef()
    {
        //Arrange
        var entityInQuery = 0;

        var entity1 = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(25)).Id;
        
        _registry.Entities.DenseSetCount.ShouldBe(1);
        _registry.Get<UnitTestComponent1>(_type1).DenseSetCount.ShouldBe(1);
        _registry.Get<UnitTestComponent2>(_type2).DenseSetCount.ShouldBe(1);
        _registry.Get<UnitTestComponent1>(_type1).ContainsUnsafe(entity1).ShouldBeTrue();
        _registry.Get<UnitTestComponent2>(_type2).ContainsUnsafe(entity1).ShouldBeTrue();
        
        var query = new EcsQuery<UnitTestComponent1, UnitTestComponent2>(_world);

        //Act 
        query.Query((ref entity, ref item1, ref item2) =>
        {
            entityInQuery = entity.Id;
            item1.Data = item2.Data;
        });
        
        //Assert
        entityInQuery.ShouldBe(entity1);
        _registry.Get<UnitTestComponent1>(_type1)[entity1].Data.ShouldBe(25);
        entityInQuery.ShouldBe(1);
    }

    [TestMethod]
    public void ShouldRegisterComponentsOnEntities()
    {
        var entity = _world.CreateEntity();
        var id = entity.Id;
        _registry.Register(id, _type1, new UnitTestComponent1());
        _registry.Has(id, _type1).ShouldBeTrue();
        
        _registry.Remove(id, _type1);
        _registry.Has(id, _type1).ShouldBeFalse();
        
    }

    [TestMethod]
    public void SparseSetShouldReuseIds()
    {
        // Arrange
        _registry.Clear();
        for (var i = 0; i < 100; i++)
        {
            var entity = _world.CreateEntity();
            var id = entity.Id;
            _registry.Register(id, _type1, new UnitTestComponent1(i));
            _registry.Get<UnitTestComponent1>(_type1).ContainsUnsafe(id).ShouldBeTrue();
        }
        for (var i = 10; i < 20; i++)
        {
            _registry.Remove(i);
            _registry.Get<UnitTestComponent1>(_type1).ContainsUnsafe(i).ShouldBeFalse();
        }

        var addedEntities = new List<int>();

        // Act
        for (var i = 0; i < 10; i++)
        {
            var entity = _world.CreateEntity();
            var id = entity.Id;
           addedEntities.Add(id);
           _registry.Get<UnitTestComponent1>(_type1).ContainsUnsafe(id).ShouldBeFalse();
        }
        
        // Assert
        for (var i = 10; i < 20; i++)
        {
            addedEntities.ShouldContain(i);
        }
        _registry.Entities.DenseSetCount.ShouldBe(100);
    }
    
    [TestMethod]
    public void QueryWithIncludeAndExclude()
    {
        //Arrange
        var countQuery1 = 0;
        
        _world.CreateEntity(
            new UnitTestComponent1(5), 
            new UnitTestComponent2(5));
        
        _world.CreateEntity(
            new UnitTestComponent1(5), 
            new UnitTestComponent2(5),
            new UnitTestComponent3(5));
        
        var countQuery2 = 0;
        var countQuery3 = 0;

        //Act 
        
        _world.CreateQuery<UnitTestComponent1, UnitTestComponent2>()
            .Query((ref entity, ref item1, ref item2) =>
        {
            countQuery1++;
        });
        
        _world.CreateQuery<UnitTestComponent1, UnitTestComponent2>()
            .WithFilter(ComponentsSignature.Create2Include1Exclude<UnitTestComponent1, UnitTestComponent2, UnitTestComponent3>())
            .Query((ref entity, ref item1, ref item2) =>
            {
                countQuery2++;
            });
        
        _world.CreateEntity(
            new UnitTestComponent1(5), 
            new UnitTestComponent2(5));
        
        _world.CreateQuery<UnitTestComponent1, UnitTestComponent2>()
            .WithFilter(ComponentsSignature.Create2Include1Exclude<UnitTestComponent1, UnitTestComponent2, UnitTestComponent3>())
            .Query((ref entity, ref item1, ref item2) =>
            {
                countQuery3++;
            });
        
        //Assert
        countQuery1.ShouldBe(2);
        countQuery2.ShouldBe(1);
        countQuery3.ShouldBe(2);
    }
    
    [TestMethod]
    public void CloneEntity()
    {
        //Arrange
        var entity = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
        
        //Act
        var alloc = GC.GetAllocatedBytesForCurrentThread();
        var clone = entity.Clone();
        Console.WriteLine("TOTAL ALLOC: " + (GC.GetAllocatedBytesForCurrentThread() - alloc));
        
        //Assert
        clone.Has<UnitTestComponent1>().ShouldBeTrue();
        clone.Has<UnitTestComponent2>().ShouldBeTrue();
        clone.GetComponent<UnitTestComponent1>().Data.ShouldBe(5);
        clone.GetComponent<UnitTestComponent2>().Data.ShouldBe(5);
        clone.Id.ShouldNotBe(entity.Id);
    }

    [TestMethod]
    public void CommandBufferTest()
    {
        //Arrange
        _world.CommandBuffer.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
        
        //Act
        _world.CommandBuffer.Flush();
        
        //Assert
        ref var entity = ref _world.GetEntityById(1);
        entity.IsAlive.ShouldBeTrue();
        entity.Has<UnitTestComponent1>().ShouldBeTrue();
        entity.Has<UnitTestComponent2>().ShouldBeTrue();
        entity.GetComponent<UnitTestComponent1>().Data.ShouldBe(5);
        entity.GetComponent<UnitTestComponent2>().Data.ShouldBe(5);
        
        //Arrange
        _world.CommandBuffer.RemoveComponent<UnitTestComponent1>(entity);
        
        //Act
        _world.CommandBuffer.Flush();
        
        //Assert
        entity.Has<UnitTestComponent1>().ShouldBeFalse();
        
        //Arrange
        _world.CommandBuffer.DestroyEntity(entity);
        
        //Act
        _world.CommandBuffer.Flush();
        
        //Assert
        entity.IsAlive.ShouldBeFalse();
    }

    [TestMethod]
    public void TreeTest()
    {
        //Arrange
        var entity = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            entity.AddChild(child);
        }

        //Act
        var count = 0;
        foreach (var child in entity.GetChildren())
        {
            count++;
            Console.WriteLine($"{entity.Id} has child id -> {child}");
        }
        
        //Assert
        count.ShouldBe(10);
        

        _world.CreateQuery<EcsTreeComponent>().Query((ref ecsEntity, ref tree) =>
        {
            Console.WriteLine($"{ecsEntity.Id}: {tree.Parent}|{tree.FirstChild}|{tree.LastChild}  {tree.PreviousSibling}|{tree.NextSibling}");
        });
        
        //Act
        Console.WriteLine("Removing child 7---------------------");
        _world.GetEntityById(7).Remove();
        
        _world.Registry.Sort();
        
        count = 0;
        foreach (var child in entity.GetChildren())
        {
            count++;
            Console.WriteLine($"{entity.Id} has child id -> {child}");
        }

        _world.CreateQuery<EcsTreeComponent>().Query((ref ecsEntity, ref tree) =>
        {
            Console.WriteLine($"{ecsEntity.Id}: {tree.Parent}|{tree.FirstChild}|{tree.LastChild}  {tree.PreviousSibling}|{tree.NextSibling}");
        });
        
        //Assert
        count.ShouldBe(9);
    }
    
    [TestMethod]
    public void TreeTest1Clone()
    {
        //Arrange
        var entity = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            entity.AddChild(child);
        }

        ConsoleOutTree(entity);
        
        //Act
        _world.GetEntityById(4).Clone();
        
        //Assert
        ConsoleOutTree(entity);
    }
    
    [TestMethod]
    public void TreeTestRecursive()
    {
        var entity = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            entity.AddChild(child);
        }
        var subEntity = entity.World.GetEntityById(5);
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            subEntity.AddChild(child);
        }
        
        ConsoleOutTree(entity);
        
        Console.WriteLine("Swapping 5---------------------");
        subEntity.SetParent(_world.GetEntityById(3));
        
        ConsoleOutTree(entity);
        
        var alloc = (float)GC.GetAllocatedBytesForCurrentThread();
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        var total = 0;
        for (int j = 0; j < 1000000; j++)
        {
            var iterator = entity.GetChildrenRecursive();
            foreach (var child in iterator)
            {
                for (int i = 0; i < child.Item2; i++)
                    total++;

                total++;
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Total: {total} Time: {(float)stopwatch.ElapsedMilliseconds}");
        Console.WriteLine("TOTAL ALLOC: " + (((float)GC.GetAllocatedBytesForCurrentThread() - alloc) / 100000));
    }
    
    [TestMethod]
    public void TreeRemapIdTest()
    {
        var entity = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            entity.AddChild(child);
        }
        var subEntity = entity.World.GetEntityById(5);
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            subEntity.AddChild(child);
        }
        
        ConsoleOutTree(entity);
        
        Console.WriteLine("---------------------");
        var alloc = (float)GC.GetAllocatedBytesForCurrentThread();
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        var total = 0;
        EcsEntity cloned = default;
        for (int j = 0; j < 10000; j++)
        {
            cloned = entity.CloneRecursive();
            total++;
        }
        stopwatch.Stop();
        Console.WriteLine($"Total: {total} Time: {(float)stopwatch.ElapsedMilliseconds}");
        

        ConsoleOutTree(cloned);
    }
    
    [TestMethod]
    public void TreeRecursiveRemoval()
    {
        var entity = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            entity.AddChild(child);
        }
        var subEntity = entity.World.GetEntityById(5);
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent1(5), new UnitTestComponent2(5));
            subEntity.AddChild(child);
        }
        
        ConsoleOutTree(entity);
        
        subEntity.RemoveRecursive();
        
        Console.WriteLine("-----------------------------");
        
        ConsoleOutTree(entity);
    }
    
    [TestMethod]
    public void TreeRecursiveQuery()
    {
        var random = Random.Shared;
        var entity = _world.CreateEntity(new UnitTestComponent1(random.Next()));
        for (int i = 0; i < 1000; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent2(random.Next()), new UnitTestComponent3(random.Next()));
            entity.AddChild(child);
        }
        var subEntity = entity.World.GetEntityById(5);
        for (int i = 0; i < 10; i++)
        {
            var child = _world.CreateEntity(new UnitTestComponent2(random.Next()), new UnitTestComponent3(random.Next()));
            subEntity.AddChild(child);
        }
        
        _world.CreateTree1GroupQuery<UnitTestComponent1, UnitTestComponent2, UnitTestComponent3>()
            .Query((ref entity1, ref entity2, ref item1, ref item2, ref item3) =>
            {
                Console.WriteLine($"GROUP_E: {entity1.Id} ITEM_E:{entity2.Id} D1:{item1.Data} D2:{item2.Data} D3:{item3.Data}");
            });
        
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        var total = 0;
        var count = 0;
        Action<int> callback = (i) => count++;
        
        for (int j = 0; j < 1000; j++)
        {
            _world.TreeService.TreeCacheService.RecursiveTreeCallBack(entity.Id, callback);
        }

        stopwatch.Stop();
        Console.WriteLine($"Total: {(float)count / 1000f} Time: {(float)stopwatch.ElapsedMilliseconds / 1000f}ms");
    }
    
    [TestMethod]
    public void TreeRecursiveQuery2()
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        
        var random = Random.Shared;
        
        for (int x = 0; x < 1000; x++)
        {
            var entity = _world.CreateEntity(new UnitTestComponent1(random.Next()));
            for (int i = 0; i < 20; i++)
            {
                var child = _world.CreateEntity(new UnitTestComponent2(random.Next()), new UnitTestComponent3(random.Next()));
                entity.AddChild(child);
            }
            var subEntity = entity.World.GetEntityById(5);
            for (int i = 0; i < 20; i++)
            {
                var child = _world.CreateEntity(new UnitTestComponent2(random.Next()), new UnitTestComponent3(random.Next()));
                subEntity.AddChild(child);
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Total entities: {_world.Registry.Entities.DenseSetCount} Build time each: {(float)stopwatch.ElapsedMilliseconds / 40000}ms");
        
        var _query = _world.CreateTree1GroupQuery<UnitTestComponent1, UnitTestComponent2, UnitTestComponent3>()
            .WithGroupFilter(ComponentsSignature.Create1Include<UnitTestComponent1>());
        
        stopwatch = new Stopwatch();
        stopwatch.Start();
        var total = 0;
        var count = 0;
        for (int j = 0; j < 1000; j++)
        {
            _query.Query((ref entity1, ref entity2, ref item1, ref item2, ref item3) =>
            {
                count++;
                total += item1.Data + item2.Data + item3.Data;
            });
        }
        stopwatch.Stop();
        Console.WriteLine($"Total: {(float)count / 1000f} Time: {(float)stopwatch.ElapsedMilliseconds / 1000f}ms");


        var query2 = _world.CreateQuery<UnitTestComponent2, UnitTestComponent3>();

        stopwatch = new Stopwatch();
        total = 0;
        count = 0;
        EcsEntity cloned = default;
        stopwatch.Start();
        for (int j = 0; j < 1000; j++)
        {
            query2.Query((ref entity2, ref item2, ref item3) =>
            {
                count++;
                total += item2.Data + item3.Data;
            });
        }
        
        stopwatch.Stop();
        Console.WriteLine($"Total: {(float)count / 1000f} Time: {(float)stopwatch.ElapsedMilliseconds / 1000f}ms");
    }

    private void ConsoleOutTree(EcsEntity entity)
    {
        
        ref var main = ref entity.GetComponent<EcsTreeComponent>();
        Console.WriteLine($"0 {entity.Id}: {main.Parent}|{main.FirstChild}|{main.LastChild}  {main.PreviousSibling}|{main.NextSibling}");
        
        var iterator = entity.GetChildrenRecursive();
        foreach (var child in iterator)
        {
            ref var currentEntity = ref _world.GetEntityById(child.Item1);
            ref var tree = ref currentEntity.GetComponent<EcsTreeComponent>();
            
            for (int i = 0; i < child.Item2; i++)
                Console.Write("├──");
            
            Console.WriteLine($"{child.Item2} {currentEntity.Id}: {tree.Parent}|{tree.FirstChild}|{tree.LastChild}  {tree.PreviousSibling}|{tree.NextSibling} ");
        }
    }
}

public struct UnitTestComponent1
{
    public int Data;

    public UnitTestComponent1(int data)
    {
        Data = data;
    }
    
}

public struct UnitTestComponent2
{
    public int Data;

    public UnitTestComponent2(int data)
    {
        Data = data;
    }
    
}

public struct UnitTestComponent3
{
    public int Data;

    public UnitTestComponent3(int data)
    {
        Data = data;
    }
    
}