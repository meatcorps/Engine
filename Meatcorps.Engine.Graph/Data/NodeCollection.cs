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
    
    public NodeCollection AddNode(Node node, PointInt position = default)
    {
        _nodes.Add(node.Duplicate().SetPosition(position));
        
        return this;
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
}