using System.Reflection;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Data;

namespace Meatcorps.Engine.Graph.InstanceGraph;

public class InstanceGraphManager: INodeBuilder
{
    private Dictionary<string, GraphImplementationInfo> _implementations = new();
    private Dictionary<string, INodeValue> _globalValues = new();
    
    public void Register(Assembly assembly)
    {
        var types = assembly.GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                type.IsDefined(typeof(GraphImplementationAttribute)));
        
        foreach (var type in types)
            Register(type);
    }

    public void Register(Type type)
    {
        var definition = type.GetCustomAttribute<GraphImplementationAttribute>();
        MethodInfo initialize = null;
        if (definition == null)
            throw new ArgumentException("Missing graph implementation attribute.");
        
        var inputs = new List<GraphPropertyBinding>();
        var outputs = new List<GraphPropertyBinding>();

        var node = new Node(definition.Name, definition.Description);
        
        foreach (var property in type.GetProperties())
        {
            var input = property.GetCustomAttribute<GraphInputAttribute>();
            var output = property.GetCustomAttribute<GraphOutputAttribute>();

            if (input != null)
            {
                inputs.Add(new GraphPropertyBinding(input.Id, property));
                node.RegisterInputs((input.Id, input.Value.Duplicate()));
            }

            if (output != null)
            {
                outputs.Add(new GraphPropertyBinding(output.Id, property));
                node.RegisterOutputs((output.Id, output.Value.Duplicate()));
            }
        }

        foreach (var method in type.GetMethods())
        {
            if (method.GetCustomAttribute<GraphInitializeAttribute>() != null)
            {
                initialize = method;
                break;
            }
        }
        
        _implementations.Add(definition.Name, new GraphImplementationInfo
        {
            ImplementationType = type,
            Definition = definition,
            Inputs = inputs.ToArray(),
            Outputs = outputs.ToArray(),
            InitializeMethod = initialize,
        });
        
        var collection = GlobalObjectManager.ObjectManager.Get<NodeSetCollection>(definition.CollectionName);
        collection ??= new NodeSetCollection(definition.CollectionName, "");
        collection.Register(node);
        collection.Builder = this;
    }

    private void CreateInstance(int id, Node node, InstanceGraphSession session)
    {
        var data = _implementations[node.Name];
        
        var instance = Activator.CreateInstance(data.ImplementationType);
        
        foreach (var output in data.Outputs) 
            output.Property.SetValue(instance, node.Outputs[output.Id]);
        
        foreach (var input in data.Inputs)
            input.Property.SetValue(instance, node.Inputs[input.Id]);
        
        session.InstanceContainer.Register(instance!, id.ToString());
        
        data.InitializeMethod?.Invoke(instance, null);
    }

    public INodeRunSession Build(UnpackedNodeCollection collection)
    {
        var session = new InstanceGraphSession
        {
            InputNode = collection.MainInputNodeIndex == -1 ? null : collection.Nodes[collection.MainInputNodeIndex],
            OutputNode = collection.MainOutputNodeIndex == -1 ? null : collection.Nodes[collection.MainOutputNodeIndex]
        };

        foreach (var node in collection.Nodes)
        {
            if (collection.MainOutputNodeIndex == node.Key || collection.MainInputNodeIndex == node.Key)
                continue;
            
            CreateInstance(node.Key, node.Value, session);
        }

        foreach (var connection in collection.Connections.Values)
        {
            var source = collection.Nodes[connection.SourceNodeId].Outputs[connection.SourceOutputId];
            var target = collection.Nodes[connection.TargetNodeId].Inputs[connection.TargetInputId];
            session.AutoSyncHandles.Add(target.AutoSyncWith(source));
        }

        foreach (var output in session.InputNode!.Outputs.Values)
        {
            if (output.Name.StartsWith("G_"))
            {
                if (!_globalValues.TryGetValue(output.Name, out var value))
                {
                    value = output.Duplicate();
                    _globalValues[output.Name] = value;
                }

                if (output.IsCompatibleWith(value))
                    session.AutoSyncHandles.Add(output.AutoSyncWith(value));
            }
        }
        
        
        foreach (var input in session.OutputNode!.Inputs.Values)
        {
            if (input.Name.StartsWith("G_"))
            {
                if (!_globalValues.TryGetValue(input.Name, out var value))
                {
                    value = input.Duplicate();
                    _globalValues[input.Name] = value;
                }

                if (input.IsCompatibleWith(value))
                    session.AutoSyncHandles.Add(value.AutoSyncWith(input));
            }
        }

        if (session.TryGetInput<InputEvent>("Initialize", out var initialize))
            initialize!.Value = default;
        
        return session;
    }
}

public class InstanceGraphSession: INodeRunSession, IDisposable
{
    public ObjectManager InstanceContainer { get; } = new();
    public List<AutoSyncHandle> AutoSyncHandles = new();
    public Node? InputNode { get; init; }
    public Node? OutputNode { get; init; }
    

    public NodeValue<T> GetInput<T>(int index) where T : notnull
    {
        if (InputNode is null)
            throw new InvalidOperationException("Input node is not set");
        
        if (InputNode.Outputs.TryGetValue(index, out var value))
            return (NodeValue<T>)value;
        
        throw new InvalidOperationException($"Input node does not have an (internally) output at index {index}");
    }

    public NodeValue<T> GetInput<T>(string name) where T : notnull
    {
        if (InputNode is null)
            throw new InvalidOperationException("Input node is not set");

        foreach (var value in InputNode.Outputs.Values)
        {
            if (value.Name.Equals(name))
                return (NodeValue<T>)value;
        }
        
        throw new InvalidOperationException($"Input node does not have an (internally) output at with name {name}");
    }

    public bool TryGetInput<T>(string name, out NodeValue<T>? value) where T : notnull
    {
        if (InputNode is not null)
            foreach (var maby in InputNode.Outputs.Values)
            {
                if (maby.Name.Equals(name))
                {
                    value = (NodeValue<T>)maby;
                    return true;
                }
            }
        
        value = null;
        return false;
    }

    public NodeValue<T> GetOutput<T>(int index) where T : notnull
    {
        if (OutputNode is null)
            throw new InvalidOperationException("Output node is not set");

        if (OutputNode.Inputs.TryGetValue(index, out var value))
            return (NodeValue<T>)value;
        
        throw new InvalidOperationException($"Output node does not have an (internally) input at index {index}");
        
    }

    public NodeValue<T> GetOutput<T>(string name) where T : notnull
    {
        if (OutputNode is null)
            throw new InvalidOperationException("Input node is not set");

        foreach (var value in OutputNode.Inputs.Values)
        {
            if (value.Name.Equals(name))
                return (NodeValue<T>)value;
        }
        
        throw new InvalidOperationException($"Output node does not have an (internally) input at with name {name}");
    }

    public bool TryGetOutput<T>(string name, out NodeValue<T>? value) where T : notnull
    {
        if (OutputNode is not null)
            foreach (var maby in OutputNode.Inputs.Values)
            {
                if (maby.Name.Equals(name))
                {
                    value = (NodeValue<T>)maby;
                    return true;
                }
            }
        
        value = null;
        return false;
    }

    public void Dispose()
    {
        if (TryGetInput<InputEvent>("Dispose", out var dispose))
            dispose!.Value = default;
        
        foreach (var handle in AutoSyncHandles)
            handle.Dispose();
        
        InstanceContainer.Dispose();
        AutoSyncHandles.Clear();
    }
}

public record GraphPropertyBinding(
    int Id,
    PropertyInfo Property);

public class GraphImplementationInfo
{
    public Type ImplementationType { get; init; }
    public GraphImplementationAttribute Definition { get; init; }

    public GraphPropertyBinding[] Inputs { get; init; }
    public GraphPropertyBinding[] Outputs { get; init; }
    
    public MethodInfo? InitializeMethod { get; init; }
}