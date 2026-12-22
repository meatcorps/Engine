using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Data;
using Meatcorps.Engine.Graph.InstanceGraph;
using Meatcorps.Engine.Graph.Services;
using Shouldly;

namespace Meatcorps.Engine.Graph.Tests;

[TestClass]
public sealed class GraphTests
{
    [TestMethod]
    public void GraphSimpleTest()
    {
        var set = new NodeSetCollection("TestNodeSet", "");
        set.Register(
            new Node("TestNodeA", "")
                .RegisterInputs(
                    (0, new NodeValue<int>("InputA", true, 5)),
                    (1, new NodeValue<int>("InputB", true, 6)),
                    (2, new NodeValue<InputEvent>("InputEvent", true))
                    )
                .RegisterOutputs(
                    (0, new NodeValue<int>("OutputA", true, 0)))
                )
            .Register(
                new Node("TestNodeB", "")
                    .RegisterInputs(
                        (0, new NodeValue<int>("InputC", true, 5)),
                        (1, new NodeValue<int>("InputB", true, 6))
                    )
                    .RegisterOutputs(
                        (0, new NodeValue<int>("OutputB", true, 7)))
                );

        var collection = new NodeCollection(set, "TestGraph", "");
        collection.RegisterInput(0, new NodeValue<int>("TestTrigger", true));
        collection.RegisterOutput(0, new NodeValue<int>("TestTriggerOut", true));
        var id1 = collection.AddNode("TestNodeA");
        var id2 = collection.AddNode("TestNodeB");
        collection.TryAddConnection(new NodeConnection(id1, 0, id2, 0));
        collection.TryAddConnection(new NodeConnection(id1, 0, id2, 1));
        
        using var memoryStream = new MemoryStream();
        using var textWriter = new StreamWriter(memoryStream);
        var serializer = new NodePersistence();
        serializer.SerializeAll(textWriter);
        textWriter.Flush();
        
        memoryStream.Seek(0, SeekOrigin.Begin);
        using var streamReader = new StreamReader(memoryStream);
        var payload = streamReader.ReadToEnd();
        Console.WriteLine(payload);
        
        memoryStream.Seek(0, SeekOrigin.Begin);
        
        var collectionManager = collection.NodeSet.CollectionManager;
        collectionManager.Reset();
        serializer.DeserializeAll(streamReader);
        var newCollection = collectionManager.GetNodeCollection("TestGraph");
        
        Console.WriteLine($"{newCollection.Name}: {newCollection.Connections.Count} - {newCollection.Nodes.Count}");
        foreach (var connection in newCollection.Connections.Values)
            Console.WriteLine($"{connection.SourceNodeId}: {connection.TargetNodeId}: {connection.SourceOutputId}: {connection.TargetInputId}");

        foreach (var node in newCollection.Nodes.Values)
        {
            Console.WriteLine($"{node.Name}: {node.Notes}");
            foreach (var input in node.Inputs.Values)
                Console.WriteLine($" - INPUT: {input.Name}: {input.GetValue()}");
            foreach (var input in node.Outputs.Values)
                Console.WriteLine($" - OUTPUT: {input.Name}: {input.GetValue()}");
        }
    }
    
    [TestMethod]
    public void TestInstanceGraph()
    {
        var InstanceGraphManager = new InstanceGraphManager();
        
        InstanceGraphManager.Register(typeof(TestImplementation1));
        InstanceGraphManager.Register(typeof(TestImplementation2));

        var collection = new NodeCollection(GlobalObjectManager.ObjectManager.Get<NodeSetCollection>("Global")!, "TestGraph");
        collection.RegisterInput(0, new NodeValue<int>("TestTrigger", true));
        collection.RegisterOutput(0, new NodeValue<int>("TestTriggerOut", true));
        var id1 = collection.AddNode("TestImplementation1");
        var id2 = collection.AddNode("TestImplementation2");
        collection.TryAddConnection(new NodeConnection(collection.MainInputNodeIndex, 0, id1, 0));
        collection.TryAddConnection(new NodeConnection(id1, 0, id2, 0));
        collection.TryAddConnection(new NodeConnection(id2, 0, collection.MainOutputNodeIndex, 0));
        
        collection.PackSelectionToNode(
            "PackedTest",
            "",
            new[] { id1, id2 });

        collection.Nodes.Count.ShouldBe(3);
        
        var unpacked = collection.Unpack();
        unpacked.Nodes.Count.ShouldBe(4);

        Console.WriteLine("Original collection nodes:");
        foreach (var node in collection.Nodes)
            Console.WriteLine($"{node.Value.Name}({node.Key})");

        Console.WriteLine("Original collection connections:");
        foreach (var connection in collection.Connections)
            Console.WriteLine($"{connection.Key}: source: {connection.Value.SourceNodeId}>{connection.Value.SourceOutputId} target {connection.Value.TargetNodeId}>{connection.Value.TargetInputId}");
        
        Console.WriteLine("Unpacked nodes:");
        foreach (var node in unpacked.Nodes)
            Console.WriteLine($"{node.Value.Name}({node.Key})");

        Console.WriteLine("Unpacked connections:");
        foreach (var connection in unpacked.Connections)
            Console.WriteLine($"{connection.Key}: source: {connection.Value.SourceNodeId}>{connection.Value.SourceOutputId} target {connection.Value.TargetNodeId}>{connection.Value.TargetInputId}");
        
        
        var session = collection.Build();
        var input = session.GetInput<int>("TestTrigger");
        var output = session.GetOutput<int>("TestTriggerOut");
        for (int i = 0; i < 10; i++)
        {
            input.Value = i;
            output.Value.ShouldBe(i);
        }
        
        if (session is IDisposable disposable)
            disposable.Dispose();
        
    }
    
    [GraphImplementation ("Global", nameof(TestImplementation1), "") ]
    public class TestImplementation1: IDisposable
    {
        [GraphInput<int>(0, nameof(Input1), true)]
        public NodeValue<int> Input1 { get; set; }
        
        [GraphOutput<int>(0, nameof(Output1), true)]
        public NodeValue<int> Output1 { get; set; }

        [GraphInitialize]
        public void Initialize()
        {
            Console.WriteLine("TestImplementation1 initialized");
            Input1.ValueChangedWithValue += i => Console.WriteLine($"TestImplementation1 Input1 changed to {i}");
            Output1.ValueChangedWithValue += i => Console.WriteLine($"TestImplementation1 Output1 changed to {i}");
            Output1.AutoSyncWith(Input1);
        }

        public void Dispose()
        {
            Console.WriteLine("TestImplementation1 disposed");
        }
    }
    
    [GraphImplementation ("Global", nameof(TestImplementation2), "") ]
    public class TestImplementation2: IDisposable
    {
        [GraphInput<int>(0, nameof(Input2), true)]
        public NodeValue<int> Input2 { get; set; }
        
        [GraphOutput<int>(0, nameof(Output2), true)]
        public NodeValue<int> Output2 { get; set; }
        
        [GraphInitialize]
        public void Initialize()
        {
            Console.WriteLine("TestImplementation2 initialized");
            Input2.ValueChangedWithValue += i => Console.WriteLine($"TestImplementation2 Input1 changed to {i}");
            Output2.ValueChangedWithValue += i => Console.WriteLine($"TestImplementation2 Output1 changed to {i}");
            Output2.AutoSyncWith(Input2);
        }

        public void Dispose()
        {
            Console.WriteLine("TestImplementation2 disposed");
        }
    }
}