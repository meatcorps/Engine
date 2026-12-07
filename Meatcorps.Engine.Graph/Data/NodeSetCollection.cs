using Meatcorps.Engine.Core.Data;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Services;

namespace Meatcorps.Engine.Graph.Data;

public class NodeSetCollection
{
    public string Name { get; set; }
    public string Description { get; set; }
    private Dictionary<string, Node> _nodes = new ();
    public INodeBuilder Builder { get; set; }
    
    public NodeCollectionManager CollectionManager { get; } = new();
    
    public NodeSetCollection(string name, string description)
    {
        Name = name;
        Description = description;
        
        GlobalObjectManager.ObjectManager.RegisterOnce(this, name);
    }

    public NodeSetCollection Register(Node node)
    {
        _nodes[node.Name] = node;
        return this;
    } 
    
    IEnumerable<string> GetNodeNames()
    {
        return _nodes.Keys;
    }

    public bool TryGetNode(string name, out Node? node)
    {
        return _nodes.TryGetValue(name, out node);
    }
}

public interface INodeBuilder
{
    public INodeRunSession Build(NodeCollection nodes);
}

public interface INodeRunSession
{
    
}