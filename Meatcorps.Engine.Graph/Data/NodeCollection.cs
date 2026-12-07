using Meatcorps.Engine.Core.Data;

namespace Meatcorps.Engine.Graph.Data;

public class NodeCollection
{
    private AutoIndexedDictionary<Node> _nodes { get; } = new AutoIndexedDictionary<Node>();
    private static Node DisabledNode => new Node("Disabled", "DO NOT USE THIS");
    public IReadOnlyDictionary<int, Node> Nodes => _nodes;
    private AutoIndexedDictionary<NodeConnection> _connections { get; } = new AutoIndexedDictionary<NodeConnection>();
    public IReadOnlyDictionary<int, NodeConnection> Connections => _connections;
    public int MainInputNodeIndex { get; private set; } = -1;
    public int MainOutputNodeIndex { get; private set; } = -1;
    public Node MainInputNode => MainInputNodeIndex == -1 ? DisabledNode : _nodes[MainInputNodeIndex];
    public Node MainOutputNode => MainOutputNodeIndex == -1 ? DisabledNode : _nodes[MainOutputNodeIndex];  
    
    public NodeSetCollection NodeSet { get; }
    
    public string Name { get; init; }
    public string Description { get; init; }
    
    public NodeCollection(NodeSetCollection nodeSet, string name = "", string description = "")
    {
        NodeSet = nodeSet;
        Name = name;
        Description = description;
        nodeSet.CollectionManager.Register(this);
    }
    
    public int AddNode(string name, PointInt position = default)
    {
        if (!NodeSet.TryGetNode(name, out var node))
            return -1;

        var newNode = node!.Duplicate().SetPosition(position);
        
        return _nodes.Add(newNode);
    }
    
    internal void Clear()
    {
        _nodes.Clear();
        _connections.Clear();
    }
    
    internal void ImportNode(int id, Node node)
    {
        _nodes.Add(id, node);
    }
    internal void ImportConnection(int id, NodeConnection connection)
    {
        _connections.Add(id, connection);
    }
    
    public NodeCollection RemoveNode(int node)
    {
        if (node == MainInputNodeIndex || node == MainOutputNodeIndex)
            return this;

        _nodes.Remove(node);
        
        var nodesToRemove = _connections
            .Where(x => x.Value.SourceNodeId == node || x.Value.TargetNodeId == node)
            .Select(x => x.Key)
            .ToArray();

        foreach (var nodeToRemove in nodesToRemove)
            _connections.Remove(nodeToRemove);

        return this;
    }

    public void CreateMainInput(Node node)
    {
        if (MainInputNodeIndex != -1)
            throw new ArgumentOutOfRangeException(nameof(node), "Only one main input node is allowed");
        MainInputNodeIndex = _nodes.Add(node.Duplicate());
    }

    public void CreateMainOutput(Node node)
    {
        if (MainOutputNodeIndex != -1)
            throw new ArgumentOutOfRangeException(nameof(node), "Only one main output node is allowed");
        MainOutputNodeIndex = _nodes.Add(node.Duplicate());
    }

    public bool TryAddConnection(NodeConnection connection)
    {
        if (!_nodes.ContainsKey(connection.SourceNodeId) || !_nodes.ContainsKey(connection.TargetNodeId))
            return false;

        if (_connections.ContainsValue(connection))
            return false;
        
        var sourceNode = _nodes[connection.SourceNodeId];
        var targetNode = _nodes[connection.TargetNodeId];
        
        if (!sourceNode.Outputs.ContainsKey(connection.SourceOutputId) || !targetNode.Inputs.ContainsKey(connection.TargetInputId))
            return false;

        var source = sourceNode.Outputs[connection.SourceOutputId];
        var target = targetNode.Inputs[connection.TargetInputId];
        
        if (!source.IsCompatibleWith(target))
            return false;
        
        if (!source.Many && SourceConnectionExist(connection.SourceNodeId, connection.SourceOutputId))
            return false;
        
        if (!target.Many && TargetConnectionExist(connection.TargetNodeId, connection.TargetInputId))
            return false;
        
        _connections.Add(connection);

        return true;
    }
    
    public NodeCollection RemoveConnection(int connectionId)
    {
        _connections.Remove(connectionId);

        return this;
    }
    
    public NodeCollection RemoveConnectionBySource(int sourceNodeId, int sourceOutputId)
    {
        foreach (var connection in _connections.ToArray())
        {
            if (connection.Value.SourceNodeId == sourceNodeId && connection.Value.SourceOutputId == sourceOutputId)
                _connections.Remove(connection.Key);
        }

        return this;
    }
    
    public NodeCollection RemoveConnectionByTarget(int targetNodeId, int targetInputId)
    {
        foreach (var connection in _connections.ToArray())
        {
            if (connection.Value.TargetNodeId == targetNodeId && connection.Value.TargetInputId == targetInputId)
                _connections.Remove(connection.Key);
        }

        return this;
    }
    
    public bool SourceConnectionExist(int node, int outputId)
    {
        foreach (var connection in _connections)
        {
            if (connection.Value.SourceNodeId == node && connection.Value.SourceOutputId == outputId)
                return true;
        }

        return false;
    }
    
    public IEnumerable<(Node, int, Node, int)> GetAllNodes()
    {
        foreach (var value in _connections.Values)
        {
            yield return (_nodes[value.SourceNodeId], value.SourceOutputId, _nodes[value.TargetNodeId], value.TargetInputId);
        }
    }

    public bool TargetConnectionExist(int node, int inputId)
    {
        foreach (var connection in _connections)
        {
            if (connection.Value.TargetNodeId == node && connection.Value.TargetInputId == inputId)
                return true;
        }

        return false;
    }
    
    public void PackCollectionToNode()
    {
        var node = new Node(Name, Description)
        {
            Notes = $"Packed collection from {NodeSet.Name} > {Name}",
        };
        node.IsNodeCollection = true;
        
        foreach (var nodeValue in MainInputNode.Inputs)
            node.RegisterInputs((nodeValue.Key, nodeValue.Value));
        foreach (var nodeValue in MainInputNode.Outputs)
            node.RegisterOutputs((nodeValue.Key, nodeValue.Value));
        
        NodeSet.Register(node);
    }

    public void PackSelectionToNode(string collectionName, string description, IEnumerable<int> selectedNodes)
    {
        var collection = new NodeCollection(NodeSet, collectionName, description);
        var inputNode = new Node("Input", "Input node for packed collection");
        var outputNode = new Node("Output", "Output node for packed collection");
        collection.CreateMainInput(inputNode);
        collection.CreateMainOutput(outputNode);
        var nodeIdMapping = new Dictionary<int, int>();
        var position = PointInt.Zero;
        var totalNodes = 0;

        var newConnections = new List<NodeConnection>();
        
        foreach (var oldId in selectedNodes)
        {
            var targetNode = _nodes[oldId];
            var newId = collection._nodes.Add(targetNode.Duplicate());
            nodeIdMapping.Add(oldId, newId);
            position += targetNode.Position;
            totalNodes++;
        }
        position /= totalNodes;

        foreach (var connection in _connections.Values)
        {
            if (nodeIdMapping.TryGetValue(connection.SourceNodeId, out var sourceId1) && nodeIdMapping.TryGetValue(connection.TargetNodeId, out var targetId1))
                collection._connections.Add(connection with { SourceNodeId = sourceId1, TargetNodeId = targetId1 });

            if (nodeIdMapping.TryGetValue(connection.SourceNodeId, out var sourceId2) && !nodeIdMapping.TryGetValue(connection.TargetNodeId, out var _))
            {
                var node = collection._nodes[sourceId2];
                var newInputPort = inputNode.Inputs.Count;
                inputNode.RegisterInputs((newInputPort, node.Inputs[connection.SourceOutputId].Duplicate()));
                collection._connections.Add(new NodeConnection(collection.MainInputNodeIndex, newInputPort, sourceId2, connection.SourceOutputId));
                newConnections.Add(connection with { TargetNodeId = -1,  TargetInputId = newInputPort });
            }
            
            if (!nodeIdMapping.TryGetValue(connection.SourceNodeId, out var _) && nodeIdMapping.TryGetValue(connection.TargetNodeId, out var targetId2))
            {
                var node = collection._nodes[targetId2];
                var newOutputPort = outputNode.Inputs.Count;
                outputNode.RegisterOutputs((newOutputPort, node.Inputs[connection.SourceOutputId].Duplicate()));
                collection._connections.Add(new NodeConnection(targetId2, connection.SourceOutputId, collection.MainOutputNodeIndex, newOutputPort));
                newConnections.Add(connection with { SourceNodeId = -1,  SourceOutputId = newOutputPort });
            }
        }
        
        collection.PackCollectionToNode();

        foreach (var selectedNode in selectedNodes)
            RemoveNode(selectedNode);
        
        var id = AddNode(collection.Name, position);

        foreach (var nodeConnection in newConnections)
        {
            if (nodeConnection.SourceNodeId == -1)
                TryAddConnection(nodeConnection with { SourceNodeId = id });
            else if (nodeConnection.TargetNodeId == -1)
                TryAddConnection(nodeConnection with { TargetNodeId = id });
        }
    }

    public UnpackedNodeCollection Unpack()
    {
        var unpacked = new UnpackedNodeCollection();

        var queue = new Queue<(HashSet<string>, NodeCollection, int)>();
        
        queue.Enqueue((new HashSet<string>(), this, -1));
        
        while (queue.TryDequeue(out var todo))
        {
            if (todo.Item1.Contains(todo.Item2.Name))
                throw new ArithmeticException("Circular reference detected. Cannot continue");

            //var
            
            foreach (var node in todo.Item2._nodes)
            {
                if (!node.Value.IsNodeCollection)
                unpacked.Nodes.Add(node.Value);
                
            }

            foreach (var connection in todo.Item2._connections)
                unpacked.Connections.Add(connection.Key, connection.Value);
        }
        
        
        return unpacked;
    }

    public INodeRunSession Build()
    {
        return NodeSet.Builder.Build(this);
    }
}

public record UnpackedNodeCollection
{
    public AutoIndexedDictionary<Node> Nodes = new ();
    public AutoIndexedDictionary<NodeConnection> Connections = new ();
}