using Meatcorps.Engine.Core.Data;

namespace Meatcorps.Engine.Graph.Data;

public class Node
{
    public string Name { get; init; }
    public string Description { get; init; }
    public string Notes { get; set; } = "";

    public bool IsNodeCollection { get; set; }
    
    public PointInt Position { get; set; }
    
    private Dictionary<int, INodeValue> _inputs { get; init; } = new();
    private Dictionary<int, INodeValue> _outputs { get; init; } = new();

    public IReadOnlyDictionary<int, INodeValue> Inputs => _inputs;
    
    public IReadOnlyDictionary<int, INodeValue> Outputs => _outputs;
    
    public Node(string name, string description)
    {
        Name = name;
        Description = description;
    }
    
    public Node SetPosition(PointInt position)
    {
        Position = position;
        return this;
    }
    
    public Node RegisterInputs(params (int, INodeValue)[] inputs)
    {
        foreach (var (key, value) in inputs)
        {
            _inputs.Add(key, value);
        }

        return this;
    }
    
    public Node RegisterOutputs(params (int, INodeValue)[] outputs)
    {
        foreach (var (key, value) in outputs)
        {
            _outputs.Add(key, value);
        }

        return this;
    }
    
    public T GetValue<T>(int key) where T : notnull
    {
        if (_outputs.TryGetValue(key, out var value))
        {
            return ((NodeValue<T>)value).Value;
        }
        
        throw new ArgumentException("Input value not found or mismatched type.");
    }
    
    public void SetValue<T>(int key, T to) where T : notnull
    {
        if (_inputs.TryGetValue(key, out var value))
        {
            ((NodeValue<T>)value).Value = to;
            return;
        }
        
        throw new ArgumentException("Input value not found or mismatched type.");
    }
    
    public void Reset()
    {
        foreach (var value in _inputs.Values)
        {
            value.Reset();
        }
        foreach (var value in _outputs.Values)
        {
            value.Reset();
        }
    }

    public Node Duplicate()
    {
        var newNode = new Node(Name, Description);
        newNode.IsNodeCollection = IsNodeCollection;
        newNode.Notes = Notes;
        foreach (var (key, value) in _inputs)
        {
            newNode._inputs.Add(key, value.Duplicate());
        }
        foreach (var (key, value) in _outputs)
        {
            newNode._outputs.Add(key, value.Duplicate());
        }
        return newNode;
    }
}