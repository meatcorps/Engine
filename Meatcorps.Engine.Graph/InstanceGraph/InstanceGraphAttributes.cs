using Meatcorps.Engine.Graph.Data;

namespace Meatcorps.Engine.Graph.InstanceGraph;

public class GraphInputAttribute<T> : GraphInputAttribute where T : notnull
{
    public GraphInputAttribute(int id, string name, bool many)
    {
        Id = id;
        Value = new NodeValue<T>(name, many);
    }
    
    public GraphInputAttribute(int id, string name, bool many, T value)
    {
        Id = id;
        Value = new NodeValue<T>(name, many, value);
    }
}

public class GraphOutputAttribute : Attribute
{
    public int Id { get; init; }
    public INodeValue Value { get; init; }
}

public class GraphOutputAttribute<T> : GraphOutputAttribute where T : notnull
{
    public GraphOutputAttribute(int id, string name, bool many)
    {
        Id = id;
        Value = new NodeValue<T>(name, many);
    }
    
    public GraphOutputAttribute(int id, string name, bool many, T value)
    {
        Id = id;
        Value = new NodeValue<T>(name, many, value);
    }
}

public class GraphInputAttribute : Attribute
{
    public int Id { get; init; }
    public INodeValue Value { get; init; }
}

public class GraphInitializeAttribute : Attribute
{
}

public class GraphImplementationAttribute: Attribute
{
    public GraphImplementationAttribute(string collectionName, string name, string description)
    {
        CollectionName = collectionName;
        Name = name;
        Description = description;
    }
    
    public string Name { get; init; }
    public string Description { get; init; }
    public string CollectionName { get; init; }
}