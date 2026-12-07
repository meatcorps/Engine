using Meatcorps.Engine.Graph.Data;

namespace Meatcorps.Engine.Graph.Services;

public class NodeCollectionManager
{
    private Dictionary<string, NodeCollection> _nodeCollections = new();
    
    public void Register(NodeCollection nodeCollection)
    {
        _nodeCollections.TryAdd(nodeCollection.Name, nodeCollection);
    }
    
    public NodeCollection? GetNodeCollection(string name)
    {
        _nodeCollections.TryGetValue(name, out var nodeCollection);
        return nodeCollection;
    }
}