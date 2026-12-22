using Meatcorps.Engine.Core.Data;

namespace Meatcorps.Engine.Graph.Data;

public class NodeCollection
{
    private AutoIndexedDictionary<Node> _nodes { get; } = new AutoIndexedDictionary<Node>();
    private static Node DisabledNode => new Node("Disabled", "DO NOT USE THIS");
    public IReadOnlyDictionary<int, Node> Nodes => _nodes;
    private AutoIndexedDictionary<NodeConnection> _connections { get; } = new AutoIndexedDictionary<NodeConnection>();
    public IReadOnlyDictionary<int, NodeConnection> Connections => _connections;
    public int MainInputNodeIndex => 0;
    public int MainOutputNodeIndex => 1;
    public Node MainInputNode => _nodes[0];
    public Node MainOutputNode => _nodes[1];

    public NodeSetCollection NodeSet { get; }

    public string Name { get; init; }
    public string Description { get; init; }

    public NodeCollection(NodeSetCollection nodeSet, string name = "", string description = "")
    {
        NodeSet = nodeSet;
        Name = name;
        Description = description;
        nodeSet.CollectionManager.Register(this);
        
        //Reserve two slots for main input and output
        _nodes.Add(new Node("Input", ""));
        _nodes.Add(new Node("Output", ""));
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

    internal void CreateMainInput(Node node)
    {
         _nodes[0] = node.Duplicate();
    }

    internal void CreateMainOutput(Node node)
    {
        _nodes[1] = node.Duplicate();
    }

    public void RegisterInput(int port, INodeValue node)
    {
        MainInputNode.RegisterOutputs((port, node));
    }
    public void RegisterOutput(int port, INodeValue node)
    {
        MainOutputNode.RegisterInputs((port, node));
    }

    public bool TryAddConnection(NodeConnection connection)
    {
        if (!_nodes.ContainsKey(connection.SourceNodeId) || !_nodes.ContainsKey(connection.TargetNodeId))
            return false;

        if (_connections.ContainsValue(connection))
            return false;

        var sourceNode = _nodes[connection.SourceNodeId];
        var targetNode = _nodes[connection.TargetNodeId];

        if (!sourceNode.Outputs.ContainsKey(connection.SourceOutputId) ||
            !targetNode.Inputs.ContainsKey(connection.TargetInputId))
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
            yield return (_nodes[value.SourceNodeId], value.SourceOutputId, _nodes[value.TargetNodeId],
                value.TargetInputId);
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
            IsNodeCollection = true
        };

        foreach (var nodeValue in MainInputNode.Outputs)
            node.RegisterInputs((nodeValue.Key, nodeValue.Value.Duplicate()));

        foreach (var nodeValue in MainOutputNode.Inputs)
            node.RegisterOutputs((nodeValue.Key, nodeValue.Value.Duplicate()));

        NodeSet.Register(node);
    }

    public void PackSelectionToNode(string collectionName, string description, IEnumerable<int> selectedNodes)
    {
        var collection = new NodeCollection(NodeSet, collectionName, description);
        collection.CreateMainInput(new Node("Input", "Input node for packed collection"));
        collection.CreateMainOutput(new Node("Output", "Output node for packed collection"));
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
            var sourceSelected = nodeIdMapping.TryGetValue(connection.SourceNodeId, out var sourceId);
            var targetSelected = nodeIdMapping.TryGetValue(connection.TargetNodeId, out var targetId);

            if (sourceSelected && targetSelected)
            {
                collection._connections.Add(connection with { SourceNodeId = sourceId, TargetNodeId = targetId });
            }
            else if (!sourceSelected && targetSelected)
            {
                var node = collection._nodes[targetId];
                var portId = collection.MainInputNode.Outputs.Count;

                collection.MainInputNode.RegisterOutputs((portId, node.Inputs[connection.TargetInputId].Duplicate()));
                collection._connections.Add(new NodeConnection(collection.MainInputNodeIndex, portId, targetId, connection.TargetInputId));

                newConnections.Add(connection with { TargetNodeId = -1, TargetInputId = portId });
            }
            else if (sourceSelected && !targetSelected)
            {
                var node = collection._nodes[sourceId];
                var portId = collection.MainOutputNode.Inputs.Count;

                collection.MainOutputNode.RegisterInputs((portId, node.Outputs[connection.SourceOutputId].Duplicate()));
                collection._connections.Add(new NodeConnection(sourceId, connection.SourceOutputId, collection.MainOutputNodeIndex, portId));

                newConnections.Add(connection with { SourceNodeId = -1, SourceOutputId = portId });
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

        var queue = new Queue<UnpackEntry>();

        var edges = new Dictionary<PortReference, List<PortReference>>();

        var incoming = new HashSet<PortReference>();

        var defaultValues = new Dictionary<PortReference, INodeValue>();

        var nextNodeId = 0;

        queue.Enqueue(new UnpackEntry(this, -1, new[] { this }));

        // PASS 1: Import nodes and temporary connections.

        while (queue.TryDequeue(out var entry))
        {
            var collection = entry.Collection;
            var isRoot = entry.ParentNodeId == -1;

            var nodeMapping = new Dictionary<int, int>();

            foreach (var (oldId, node) in collection.Nodes)
            {
                // Internal boundary nodes don't get imported.
                if (!isRoot && (oldId == collection.MainInputNodeIndex || oldId == collection.MainOutputNodeIndex))
                    continue;

                var newId = nextNodeId++;
                nodeMapping.Add(oldId, newId);

                if (!node.IsNodeCollection)
                {
                    unpacked.Nodes.Add(newId, node.Duplicate());
                    unpacked.NodeMetaData.Add(new NodeMetaData(collection.Name, oldId, newId));
                    continue;
                }

                var child = collection.NodeSet.CollectionManager
                    .GetNodeCollection(node.Name);

                if (child == null)
                    throw new InvalidOperationException($"Collection '{node.Name}' not found.");

                if (entry.Breadcrumbs.Contains(child))
                {
                    var path = string.Join(" > ", entry.Breadcrumbs.Select(x => x.Name)
                            .Append(child.Name));

                    throw new InvalidOperationException(
                        $"Circular collection reference: {path}");
                }

                // Preserve configured values of packed inputs.
                foreach (var (portId, value) in node.Inputs)
                    defaultValues.Add(new PortReference(newId, portId, false), value);

                // Preserve defaults of unconnected child outputs.
                foreach (var (portId, value) in child.MainOutputNode.Inputs)
                    defaultValues.Add(new PortReference(newId, portId, true), value);

                queue.Enqueue(new UnpackEntry(child, newId, entry.Breadcrumbs.Append(child).ToArray()));
            }

            // Preserve the external interface of the root.
            if (isRoot)
            {
                if (collection.MainInputNodeIndex != -1)
                    unpacked.MainInputNodeIndex = nodeMapping[collection.MainInputNodeIndex];

                if (collection.MainOutputNodeIndex != -1)
                    unpacked.MainOutputNodeIndex = nodeMapping[collection.MainOutputNodeIndex];
            }

            // Convert local ports into globally unique endpoints.
            PortReference MapPort(int nodeId, int portId, bool isOutput)
            {
                if (!isRoot)
                {
                    if (nodeId == collection.MainInputNodeIndex)
                    {
                        if (!isOutput)
                            throw new InvalidOperationException(
                                "Invalid main input connection.");

                        return new PortReference(
                            entry.ParentNodeId, portId, false);
                    }

                    if (nodeId == collection.MainOutputNodeIndex)
                    {
                        if (isOutput)
                            throw new InvalidOperationException(
                                "Invalid main output connection.");

                        return new PortReference(
                            entry.ParentNodeId, portId, true);
                    }
                }

                return new PortReference(
                    nodeMapping[nodeId], portId, isOutput);
            }

            foreach (var connection in collection.Connections.Values)
            {
                var source = MapPort(connection.SourceNodeId, connection.SourceOutputId, true);

                var target = MapPort(connection.TargetNodeId, connection.TargetInputId, false);

                if (!edges.TryGetValue(source, out var targets))
                {
                    targets = new List<PortReference>();
                    edges.Add(source, targets);
                }

                targets.Add(target);
                incoming.Add(target);
            }
        }

        // PASS 2: Resolve temporary connections.

        IEnumerable<PortReference> Resolve(PortReference source)
        {
            if (!edges.ContainsKey(source))
                yield break;

            var pending = new Queue<PortReference>();
            var visited = new HashSet<PortReference>();

            pending.Enqueue(source);
            visited.Add(source);

            while (pending.TryDequeue(out var current))
            {
                if (!edges.TryGetValue(current, out var targets))
                    continue;

                foreach (var target in targets)
                {
                    if (!visited.Add(target))
                        continue;

                    // We reached an actual imported node.
                    if (unpacked.Nodes.ContainsKey(target.NodeId))
                    {
                        yield return target;
                        continue;
                    }

                    // Virtual endpoint: continue traversing.
                    pending.Enqueue(target);
                }
            }
        }

        var registered = new HashSet<NodeConnection>();
        var occupiedSinglePorts = new HashSet<PortReference>();
        var connectedInputs = new HashSet<PortReference>();

        foreach (var (nodeId, node) in unpacked.Nodes)
        {
            foreach (var (outputId, output) in node.Outputs)
            {
                var source = new PortReference(nodeId, outputId, true);

                foreach (var target in Resolve(source))
                {
                    var connection = new NodeConnection(source.NodeId, source.PortId, target.NodeId, target.PortId);

                    if (!registered.Add(connection))
                        continue;

                    var input = unpacked.Nodes[target.NodeId].Inputs[target.PortId];

                    if (!output.IsCompatibleWith(input))
                        throw new InvalidOperationException(
                            $"Incompatible unpacked connection: {connection}");

                    if ((!output.Many && !occupiedSinglePorts.Add(source)) || (!input.Many && !occupiedSinglePorts.Add(target)))
                    {
                        throw new InvalidOperationException(
                            $"Connection limit exceeded: {connection}");
                    }

                    unpacked.Connections.Add(unpacked.Connections.Count, connection);

                    connectedInputs.Add(target);
                }
            }
        }

        // Apply defaults from disconnected virtual ports.

        var initializedInputs = new HashSet<PortReference>();

        foreach (var (source, value) in defaultValues)
        {
            // A connected virtual port doesn't use its default.
            if (incoming.Contains(source))
                continue;

            foreach (var target in Resolve(source))
            {
                if (connectedInputs.Contains(target))
                    continue;

                if (!initializedInputs.Add(target))
                    throw new InvalidOperationException(
                        $"Multiple defaults for input {target}");

                unpacked.Nodes[target.NodeId]
                    .Inputs[target.PortId]
                    .SetValue(value.GetValue(), import: true);
            }
        }

        return unpacked;
    }

    public INodeRunSession Build()
    {
        return NodeSet.Builder.Build(Unpack());
    }

    private readonly record struct PortReference(int NodeId, int PortId, bool IsOutput);
    private record UnpackEntry(NodeCollection Collection, int ParentNodeId, NodeCollection[] Breadcrumbs);
}

public record UnpackedNodeCollection
{
    public AutoIndexedDictionary<Node> Nodes = new();
    public AutoIndexedDictionary<NodeConnection> Connections = new();
    
    public int MainInputNodeIndex { get; set; } = -1;

    public int MainOutputNodeIndex { get; set; } = -1;
    
    public List<NodeMetaData> NodeMetaData = new();
    
    public UnpackedNodeCollection Duplicate()
    {
        var collection =  new UnpackedNodeCollection
        {
            Nodes = new AutoIndexedDictionary<Node>(),
            Connections = Connections,
            MainInputNodeIndex = MainInputNodeIndex,
            MainOutputNodeIndex = MainOutputNodeIndex
        };

        foreach (var item in Nodes)
        {
            collection.Nodes[item.Key] = item.Value.Duplicate();
        }
        return collection;
    }
}

public record NodeMetaData(string collectionName, int originalNodeId, int mappedNodeId);