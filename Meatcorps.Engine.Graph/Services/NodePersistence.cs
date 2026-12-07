using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Data;
using Newtonsoft.Json;

namespace Meatcorps.Engine.Graph.Services;

public class NodePersistence
{
    public void Serialize(NodeCollection collection, StreamWriter writer)
    {
        var nodeCollectionDto = new NodeCollectionDto
        {
            Name = collection.Name,
            Description = collection.Description,
            NodeSetName = collection.NodeSet.Name,
            Connections = new Dictionary<int, NodeConnection>(collection.Connections),
            Nodes = new Dictionary<int, NodeDto>(
                collection.Nodes.Select(x => 
                    new KeyValuePair<int, NodeDto>(x.Key, 
                        new NodeDto
                        {
                            Inputs = new Dictionary<int, object>(x
                                .Value.Inputs.Select(i => new KeyValuePair<int, object>(i.Key, i.Value.GetValue()))),
                            Outputs = new Dictionary<int, object>(x
                                .Value.Outputs.Select(i => new KeyValuePair<int, object>(i.Key, i.Value.GetValue()))),
                            Name = x.Value.Name,
                            Notes = x.Value.Notes
                        }))
                )
        };
        
        writer.Write(JsonConvert.SerializeObject(nodeCollectionDto, Formatting.Indented));
    }

    public NodeCollection Deserialize(StreamReader reader)
    {
        var nodeCollectionDto = JsonConvert.DeserializeObject<NodeCollectionDto>(reader.ReadToEnd());
        var set = GlobalObjectManager.ObjectManager.Get<NodeSetCollection>(nodeCollectionDto.NodeSetName);

        if (set == null)
            throw new Exception($"Node set {nodeCollectionDto.NodeSetName} not found");
        
        var collection = new NodeCollection(set, nodeCollectionDto.Name, nodeCollectionDto.Description);

        foreach (var nodeRaw in nodeCollectionDto.Nodes)
        {
            if (!set.TryGetNode(nodeRaw.Value.Name, out var node))
                throw new Exception($"Node {nodeRaw.Value.Name} not found in node set {nodeCollectionDto.NodeSetName}");

            node = node!.Duplicate();
            node.Notes = nodeRaw.Value.Notes;
            
            foreach (var input in nodeRaw.Value.Inputs)
                node.Inputs[input.Key].SetValue(input.Value);
            
            foreach (var output in nodeRaw.Value.Inputs)
                node.Inputs[output.Key].SetValue(output.Value);
            
            collection.ImportNode(nodeRaw.Key, node);
        }

        foreach (var connection in nodeCollectionDto.Connections)
            collection.ImportConnection(connection.Key, connection.Value);
        
        return collection;
    }
}

public readonly record struct NodeCollectionDto
{
    public string Name { get; init; }
    public string Description { get; init; }
    public string NodeSetName { get; init; }
    public Dictionary<int, NodeConnection> Connections { get; init; }
    public Dictionary<int, NodeDto> Nodes { get; init; }
}

public readonly record struct NodeDto
{
    public string Name { get; init; }
    public string Notes { get; init; }
    public Dictionary<int, object> Inputs { get; init; }
    public Dictionary<int, object> Outputs { get; init; }
}