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
        GlobalObjectManager.ObjectManager.RegisterList<NodeSetCollection>();
        GlobalObjectManager.ObjectManager.Add(this);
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
    public INodeRunSession Build(UnpackedNodeCollection nodes);
}

public interface INodeRunSession
{
    public NodeValue<T> GetInput<T>(int index) where T : notnull;
    public NodeValue<T> GetInput<T>(string name) where T : notnull;
    public bool TryGetInput<T>(string name, out NodeValue<T>? value) where T : notnull;
    public NodeValue<T> GetOutput<T>(int index) where T : notnull;
    public NodeValue<T> GetOutput<T>(string name) where T : notnull;
    public bool TryGetOutput<T>(string name, out NodeValue<T>? value) where T : notnull;
    
    
}