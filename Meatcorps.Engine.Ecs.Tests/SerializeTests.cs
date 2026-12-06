using System.Buffers;
using System.Diagnostics;
using System.Drawing;
using System.Numerics;
using System.Text.Json;
using Meatcorps.Engine.Core.Data;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Persistence;
using Meatcorps.Engine.Ecs.Persistence.Serializers;
using Meatcorps.Engine.Ecs.Query;
using Meatcorps.Engine.Ecs.Services;
using MessagePack;
using Shouldly;
using SizeF = Meatcorps.Engine.Core.Data.SizeF;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class SerializeTests
{
    [TestMethod]
    public async Task Test_Serialize()
    {
        using var memoryStream = new MemoryStream();
        var component = new SerializeComponent();
        MessagePackSerializer.Typeless.Serialize(memoryStream, new StartSerializer());
        MessagePackSerializer.Typeless.Serialize(memoryStream, component);
        MessagePackSerializer.Typeless.Serialize(memoryStream, new TestStruct { Name = "Test"});
        MessagePackSerializer.Typeless.Serialize(memoryStream, new StopSerializer());
        memoryStream.Position = 0;


        var json = MessagePackSerializer.ConvertToJson(memoryStream.ToArray());
        
        using var doc = JsonDocument.Parse(json);
        var pretty = JsonSerializer.Serialize(doc, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        Console.WriteLine(json);
        
        memoryStream.Position = 0;
        
        using (var streamReader = new MessagePackStreamReader(memoryStream))
        {
            
            while (await streamReader.ReadAsync(CancellationToken.None) is ReadOnlySequence<byte> msgpack)
            {
                var data = MessagePackSerializer.Typeless.Deserialize(msgpack);
                if (data.GetType() == typeof(StartSerializer))
                {
                    Console.WriteLine("Start");
                }
                else if (data.GetType() == typeof(StopSerializer))
                {
                    Console.WriteLine("Stop");
                }
                Console.WriteLine(data.GetType().FullName);
                Console.WriteLine(data.ToString());
            }
        }
    }

    [TestMethod]
    public void TestSerializeWorldSave()
    {
        using var world = EcsWorld.CreateOrGet(1);
        var serializer = new EcsPersistenceService(MessagePackSerializerOptions.Standard)
            .AddHandler(new ComponentTypeSerializer())
            .AddHandler(new EntityComponentSerializer())
            .AddHandler(new RelationSerializer());

        for (int i = 0; i < 100000; i++)
        {
            world.CreateEntity(new SerializeComponent(), new TestStruct("Test" + i));
        }
        
        world.GetEntityById(5).AddRelationsDirectedPair(world.GetEntityById(6), new TestRelation());
        var stopWatch = new Stopwatch();
        var totalTime = 0L;
        stopWatch.Start();
        for (int i = 0; i < 10; i++)
        {
            using var stream = File.Open("test.neuro", FileMode.Create);
            serializer.SaveWorld(world, stream);
        }
        stopWatch.Stop();
        totalTime += stopWatch.ElapsedMilliseconds;
        Console.WriteLine($"Time: {(float)totalTime / 10}ms");
    }

    [TestMethod]
    public async Task TestSerializeShouldIgnoreDoNotSerialize()
    {
        // arrange
        using var world = EcsWorld.CreateOrGet(1);
        using var world2 = EcsWorld.CreateOrGet(2);
        
        var serializer = new EcsPersistenceService(MessagePackSerializerOptions.Standard)
            .AddHandler(new ComponentTypeSerializer())
            .AddHandler(new EntityComponentSerializer())
            .AddHandler(new RelationSerializer());

        for (int i = 0; i < 10; i++)
        {
            world.CreateEntity(new SerializeComponent(), new TestStruct("Test" + i));
        }
        var firstEntity = world.GetEntityById(1);
        firstEntity.AddRelationsDirectedPair(world.GetEntityById(2), new TestRelation());
        
        var entity = world.CreateEntity(new SerializeComponent(), new TestStruct("Test20"), new EcsDoNotSerialize());
        var entity2 = world.CreateEntity(new SerializeComponent(), new TestStruct("Test21"), new EcsDoNotSerialize());
        entity.AddChild(entity2);
        entity.AddRelationsDirectedPair(entity2, new TestRelation());

        world.CycleService.PreUpdate(0.01f);
        
        // act
        using var stream = new MemoryStream();
        serializer.SaveWorld(world, stream);
        stream.Position = 0;
        await serializer.LoadWorldAsync(world2, stream);
        world2.CycleService.PreUpdate(0.01f);
        
        // assert
        var totalEntities = 0;
        world2.CreateQuery<SerializeComponent, TestStruct>().Query((ref entity, ref item1, ref item2) =>
        {
            totalEntities++;
        });
        
        var totalRelations1 = 0;
        var totalRelations2 = 0;
        world.CreateRelationQuery<TestRelation>().Query((ref entity1, ref item1, ref entity2, ref item2) =>
        {
            totalRelations1++;
            Console.WriteLine($"Relation found between entities {entity1} and {entity2}");
        });
        world2.CreateRelationQuery<TestRelation>().Query((ref entity1, ref item1, ref entity2, ref item2) =>
        {
            totalRelations2++;
            Console.WriteLine($"Relation found between entities {entity1} and {entity2}");
        });
        
        totalEntities.ShouldBe(10);
        totalRelations1.ShouldBe(2);
        totalRelations2.ShouldBe(1);
    }
    
    [TestMethod]
    [Ignore] // Test.neuro this test is not valid. It should create one as well.
    public async Task TestSerializeWorldLoad()
    {
        using var world = EcsWorld.CreateOrGet(1);
        var serializer = new EcsPersistenceService(MessagePackSerializerOptions.Standard)
            .AddHandler(new ComponentTypeSerializer())
            .AddHandler(new EntityComponentSerializer())
            .AddHandler(new RelationSerializer());
        
        var stopWatch = new Stopwatch();
        var totalTime = 0L;
        stopWatch.Start();
        
        using var stream = File.Open("test.neuro", FileMode.Open);
        await serializer.LoadWorldAsync(world, stream);
        stopWatch.Stop();
        totalTime += stopWatch.ElapsedMilliseconds;
        Console.WriteLine($"Time: {(float)totalTime}ms");
        
        world.CycleService.PreUpdate(0.01f);
        
        var totalEntities = 0;
        world.CreateQuery<SerializeComponent, TestStruct>().Query((ref entity, ref item1, ref item2) =>
        {
            totalEntities++;
        });
        
        var totalRelations = 0;
        world.CreateRelationQuery<TestRelation>().Query((ref entity1, ref item1, ref entity2, ref item2) =>
        {
            totalRelations++;
            Console.WriteLine($"Relation found between entities {entity1} and {entity2}");
        });
        
        var components = EcsComponentRegistry.GetComponents();
        components.Length.ShouldBe(4);
        totalEntities.ShouldBe(100000);
        totalRelations.ShouldBe(1);
    }
    
    [TestMethod]
    public void Test_CloneStripsDoNotSerialize()
    {
        using var world = EcsWorld.CreateOrGet(1);
    
        var entity = world.CreateEntity(new EcsDoNotSerialize());
        var clone = entity.CloneRecursive();
    
        Console.WriteLine(entity.DebugInfo());
        Console.WriteLine(clone.DebugInfo());
        
        clone.Has<EcsDoNotSerialize>().ShouldBeFalse();
        entity.Has<EcsDoNotSerialize>().ShouldBeTrue(); // original untouched
    }
}

public struct StartSerializer
{
    private string type;
}

public struct StopSerializer
{
}

public struct TestRelation {}

public struct SerializeComponent: IEqualityComparer<SerializeComponent>
{
    public int Value;
    public string Name;
    public bool IsActive;
    public float Health;
    public Rectangle Sprite1;
    public Vector2 Position;
    public SizeF SizeF;
    public RectF RectF;
    public PointInt PointInt;
    
    //[IgnoreMember]
    //public Action Action;

    public SerializeComponent()
    {
        Value = 4;
        Name = "Default";
        IsActive = true;
        Health = 100.5f;
        Sprite1 = new Rectangle(5, 6, 10, 10);
        Position = new Vector2(12, 13);
        SizeF = new SizeF(42, 12);
        RectF = new RectF(34, 2, 4, 2);
        PointInt = new PointInt(2, 1);
    }
    
    public bool Equals(SerializeComponent x, SerializeComponent y)
    {
        return x.GetHashCode() == y.GetHashCode();
    }

    public int GetHashCode(SerializeComponent obj)
    {
        var hashCode = new HashCode();
        hashCode.Add(obj.Value);
        hashCode.Add(obj.Name);
        hashCode.Add(obj.IsActive);
        hashCode.Add(obj.Health);
        hashCode.Add(obj.Sprite1);
        hashCode.Add(obj.Position);
        hashCode.Add(obj.SizeF);
        hashCode.Add(obj.RectF);
        hashCode.Add(obj.PointInt);
        return hashCode.ToHashCode();
    }

    public override string ToString()
    {
        return $"SerializeComponent({Value}, {Name}, {IsActive}, {Health}, {Sprite1}, {Position}, {SizeF}, {RectF}, {PointInt})";
    }
}