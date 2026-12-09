using Meatcorps.Engine.Graph.Data;

namespace Meatcorps.Engine.Graph.Services;

public class NodeCollectionManager
{
    private Dictionary<string, NodeCollection> _nodeCollections = new();
    
    public void Register(NodeCollection nodeCollection)
    {
        _nodeCollections.TryAdd(nodeCollection.Name, nodeCollection);
    }
    
    public IEnumerable<NodeCollection> GetAll()
    {
        return _nodeCollections.Values;
    }
    
    public void Reset()
    {
        _nodeCollections.Clear();
    }
    
    public NodeCollection? GetNodeCollection(string name)
    {
        _nodeCollections.TryGetValue(name, out var nodeCollection);
        return nodeCollection;
    }
}