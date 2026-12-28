using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Data;

namespace Meatcorps.Engine.Graph.InstanceGraph;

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