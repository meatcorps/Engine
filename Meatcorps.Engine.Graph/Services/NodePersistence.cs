using System.Numerics;
using System.Text;
using Meatcorps.Engine.Core.Data;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Data;
using MessagePack;
using MessagePack.Resolvers;
using Newtonsoft.Json;

namespace Meatcorps.Engine.Graph.Services;

public class NodePersistence
{
    private Dictionary<string, INodeValue> _nodeValueRegistry = new Dictionary<string, INodeValue>();
    private Dictionary<Type, string> _nodeValueRegistryLookup = new Dictionary<Type, string>();
    public MessagePackSerializerOptions MessagePackOptions { get; set; } = MessagePackSerializerOptions.Standard.WithResolver(ContractlessStandardResolver.Instance);
    
    private JsonSerializerSettings _serializerSettings = new JsonSerializerSettings
    {
        TypeNameHandling = TypeNameHandling.Auto,
        Formatting = Formatting.Indented
    };

    public NodePersistence()
    {
        // Boolean
        RegisterValueType<bool>("bool");

        // Integer types
        RegisterValueType<byte>("byte");
        RegisterValueType<sbyte>("sbyte");
        RegisterValueType<short>("short");
        RegisterValueType<ushort>("ushort");
        RegisterValueType<int>("int");
        RegisterValueType<uint>("uint");
        RegisterValueType<long>("long");
        RegisterValueType<ulong>("ulong");

        // Floating point types
        RegisterValueType<float>("float");
        RegisterValueType<double>("double");
        RegisterValueType<decimal>("decimal");

        // Text
        RegisterValueType<char>("char");
        RegisterValueType<string>("string");

        // System types
        RegisterValueType<Guid>("guid");
        RegisterValueType<DateTime>("datetime");
        RegisterValueType<DateTimeOffset>("datetimeoffset");
        RegisterValueType<TimeSpan>("timespan");
        RegisterValueType<DateOnly>("dateonly");
        RegisterValueType<TimeOnly>("timeonly");

        // System.Numerics
        RegisterValueType<Vector2>("vector2");
        RegisterValueType<Vector3>("vector3");
        RegisterValueType<Vector4>("vector4");
        RegisterValueType<Quaternion>("quaternion");
        RegisterValueType<Matrix3x2>("matrix3x2");
        RegisterValueType<Matrix4x4>("matrix4x4");
        RegisterValueType<Plane>("plane");

        // Meatcorps.Engine.Core
        RegisterValueType<PointInt>("pointint");
        
        // Node
        RegisterValueType<InputEvent>("inputevent");
    }

    public NodePersistence RegisterValueType<T>(string name) where T : notnull
    {
        if (_nodeValueRegistry.ContainsKey(name))
            throw new ArgumentException($"A node value type with the name '{name}' is already registered.");

        _nodeValueRegistry[name] = new NodeValue<T>();
        _nodeValueRegistryLookup[typeof(T)] = name;
        return this;
    }
    
    public void SerializeAll(StreamWriter writer)
    {
        var list = new List<NodeCollectionDto>();
        foreach (var set in GlobalObjectManager.ObjectManager.GetList<NodeSetCollection>())
        {
            foreach (var collection in set.CollectionManager.GetAll())
            {
                list.Add(new NodeCollectionDto
                {
                    Name = collection.Name,
                    Description = collection.Description,
                    NodeSetName = collection.NodeSet.Name,
                    Connections = new Dictionary<int, NodeConnection>(collection.Connections),
                    Inputs = new Dictionary<int, INodeValue>(collection.MainInputNode.Outputs),
                    Outputs = new Dictionary<int, INodeValue>(collection.MainOutputNode.Inputs),
                    Nodes = new Dictionary<int, NodeDto>(
                        collection.Nodes
                            .Where(x => x.Key != collection.MainInputNodeIndex && x.Key != collection.MainOutputNodeIndex)
                            .Select(x => 
                            new KeyValuePair<int, NodeDto>(x.Key, 
                                new NodeDto
                                {
                                    Inputs = new Dictionary<int, object>(x
                                        .Value.Inputs.Select(i => new KeyValuePair<int, object>(i.Key, i.Value.GetValue()))),
                                    Outputs = new Dictionary<int, object>(x
                                        .Value.Outputs.Select(i => new KeyValuePair<int, object>(i.Key, i.Value.GetValue()))),
                                    Name = x.Value.Name,
                                    Notes = x.Value.Notes,
                                    IsNodeCollection = x.Value.IsNodeCollection,
                                    PositionX = x.Value.Position.X,
                                    PositionY = x.Value.Position.Y
                                }))
                    )
                });
            }
        }
        
        
        writer.Write(JsonConvert.SerializeObject(list, _serializerSettings));
    }

    public void DeserializeAll(StreamReader reader)
    {
        var nodeCollectionDtos = JsonConvert.DeserializeObject<List<NodeCollectionDto>>(reader.ReadToEnd(), _serializerSettings);

        foreach (var nodeCollectionDto in nodeCollectionDtos)
        {
            var set = GlobalObjectManager.ObjectManager.Get<NodeSetCollection>(nodeCollectionDto.NodeSetName);

            if (set == null)
                throw new Exception($"Node set {nodeCollectionDto.NodeSetName} not found");
        
            var collection = new NodeCollection(set, nodeCollectionDto.Name, nodeCollectionDto.Description);

            var inputNode = new Node("Input", "");
            foreach (var inputValues in nodeCollectionDto.Inputs)
                inputNode.RegisterOutputs((inputValues.Key, inputValues.Value));
            
            var outputNode = new Node("Output", "");
            foreach (var outputValues in nodeCollectionDto.Outputs)
                outputNode.RegisterInputs((outputValues.Key, outputValues.Value));

            collection.CreateMainInput(inputNode);
            collection.CreateMainOutput(outputNode);
            
            foreach (var nodeRaw in nodeCollectionDto.Nodes)
            {
                if (!set.TryGetNode(nodeRaw.Value.Name, out var node))
                    throw new Exception($"Node {nodeRaw.Value.Name} not found in node set {nodeCollectionDto.NodeSetName}");

                node = node!.Duplicate();
                node.Notes = nodeRaw.Value.Notes;
                node.Position = new PointInt(nodeRaw.Value.PositionX, nodeRaw.Value.PositionY);
            
                foreach (var input in nodeRaw.Value.Inputs)
                    node.Inputs[input.Key].SetValue(input.Value, true);
            
                foreach (var output in nodeRaw.Value.Outputs)
                    node.Outputs[output.Key].SetValue(output.Value, true);
            
                collection.ImportNode(nodeRaw.Key, node);
            }

            foreach (var connection in nodeCollectionDto.Connections)
                collection.ImportConnection(connection.Key, connection.Value);
        }
    }

    public void SerializeRuntime(UnpackedNodeCollection collection, Stream stream)
    {
        using var writer = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
        writer.Write(1);
        writer.Write(collection.MainInputNodeIndex);
        writer.Write(collection.MainOutputNodeIndex);
        
        writer.Write(collection.NodeMetaData.Count);

        foreach (var nodeMetaData in collection.NodeMetaData)
        {
            writer.Write(nodeMetaData.collectionName);
            writer.Write(nodeMetaData.mappedNodeId);
            writer.Write(nodeMetaData.originalNodeId);
        }
        
        writer.Write(collection.Connections.Count);
        foreach (var connection in collection.Connections)
        {
            writer.Write(connection.Key);
            writer.Write(connection.Value.SourceNodeId);
            writer.Write(connection.Value.SourceOutputId);
            writer.Write(connection.Value.TargetNodeId);
            writer.Write(connection.Value.TargetInputId);
        }

        writer.Write(collection.Nodes.Count);
        foreach (var node in collection.Nodes)
        {
            writer.Write(node.Key);
            writer.Write(node.Value.Name);
            writer.Write(node.Value.Inputs.Count);
            foreach (var input in node.Value.Inputs)
            {
                writer.Write(input.Key);
                writer.Write(input.Value.Name);
                writer.Write(_nodeValueRegistryLookup[input.Value.GetValueType()]);
                var data = MessagePackSerializer.Serialize(input.Value.GetValueType(), input.Value.GetValue(), MessagePackOptions);
                writer.Write(data.Length);
                writer.Write(data);
            }
            writer.Write(node.Value.Outputs.Count);
            foreach (var output in node.Value.Outputs)
            {
                writer.Write(output.Key);
                writer.Write(output.Value.Name);
                writer.Write(_nodeValueRegistryLookup[output.Value.GetValueType()]);
                var data = MessagePackSerializer.Serialize(output.Value.GetValueType(), output.Value.GetValue(), MessagePackOptions);
                writer.Write(data.Length);
                writer.Write(data);
            }
        }
    }
    
    public UnpackedNodeCollection DeserializeRuntime(Stream stream)
    {
        using var reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);

        var version = reader.ReadInt32();
        if (version != 1)
            throw new NotSupportedException($"Runtime graph version {version} is not supported.");

        var collection = new UnpackedNodeCollection
        {
            MainInputNodeIndex = reader.ReadInt32(),
            MainOutputNodeIndex = reader.ReadInt32()
        };
        
        var nodeMetaDataCount = reader.ReadInt32();
        for (var i = 0; i < nodeMetaDataCount; i++)
        {
            var collectionName = reader.ReadString();
            var mappedNodeId = reader.ReadInt32();
            var originalNodeId = reader.ReadInt32();

            collection.NodeMetaData.Add(new NodeMetaData(collectionName, mappedNodeId, originalNodeId));
        }

        var connectionCount = reader.ReadInt32();
        for (var i = 0; i < connectionCount; i++)
        {
            var id = reader.ReadInt32();
            var sourceNodeId = reader.ReadInt32();
            var sourceOutputId = reader.ReadInt32();
            var targetNodeId = reader.ReadInt32();
            var targetInputId = reader.ReadInt32();

            collection.Connections.Add(id, new NodeConnection(sourceNodeId, sourceOutputId, targetNodeId, targetInputId));
        }

        var nodeCount = reader.ReadInt32();
        for (var i = 0; i < nodeCount; i++)
        {
            var id = reader.ReadInt32();
            var node = new Node(reader.ReadString(), "");

            var inputCount = reader.ReadInt32();
            for (var j = 0; j < inputCount; j++)
                node.RegisterInputs(DeserializeRuntimeValue(reader));

            var outputCount = reader.ReadInt32();
            for (var j = 0; j < outputCount; j++)
                node.RegisterOutputs(DeserializeRuntimeValue(reader));

            collection.Nodes.Add(id, node);
        }

        return collection;
    }
    
    private (int, INodeValue) DeserializeRuntimeValue(BinaryReader reader)
    {
        var id = reader.ReadInt32();
        var name = reader.ReadString();
        var typeName = reader.ReadString();

        if (!_nodeValueRegistry.TryGetValue(typeName, out var prototype))
            throw new InvalidOperationException($"Node value type '{typeName}' is not registered.");

        var length = reader.ReadInt32();
        var data = reader.ReadBytes(length);

        if (data.Length != length)
            throw new EndOfStreamException($"Unexpected end of stream while reading node value '{name}'.");

        var value = MessagePackSerializer.Deserialize(prototype.GetValueType(), data, MessagePackOptions);

        return (id, prototype.Duplicate(name, false, value!));
    }
}

public readonly record struct NodeCollectionDto
{
    public string Name { get; init; }
    public string Description { get; init; }
    public string NodeSetName { get; init; }
    public Dictionary<int, INodeValue> Inputs { get; init; }
    public Dictionary<int, INodeValue> Outputs { get; init; }
    public Dictionary<int, NodeConnection> Connections { get; init; }
    public Dictionary<int, NodeDto> Nodes { get; init; }
}

public readonly record struct NodeDto
{
    public string Name { get; init; }
    public string Notes { get; init; }
    public bool IsNodeCollection { get; init; }
    public int PositionX { get; init; }
    public int PositionY { get; init; }
    public Dictionary<int, object> Inputs { get; init; }
    public Dictionary<int, object> Outputs { get; init; }
}