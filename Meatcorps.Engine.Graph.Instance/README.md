# Meatcorps.Engine.Graph.Instance

`Meatcorps.Engine.Graph.Instance` builds runnable sessions from graphs defined with `Meatcorps.Engine.Graph`. It creates an object for each node, binds its typed ports, and propagates value changes along graph connections.

## Install

```sh
dotnet add package Meatcorps.Engine.Graph.Instance --prerelease
```

The project declares .NET 10; the repository's shared build configuration also lists .NET 8 and .NET 10 as target frameworks. It references `Meatcorps.Engine.Graph` and `Meatcorps.Engine.Jobs`.

## Define and run a node

Mark a public, non-abstract class with `GraphImplementation` and expose its ports as public writable `NodeValue<T>` properties. Register the class before constructing a graph. The manager creates the named node set if necessary and assigns itself as its builder.

```csharp
using System;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Data;
using Meatcorps.Engine.Graph.InstanceGraph;

var manager = new InstanceGraphManager();
manager.Register(typeof(DoubleNode));

var set = GlobalObjectManager.ObjectManager.Get<NodeSetCollection>("Example")!;
var graph = new NodeCollection(set, "DoubleGraph", "Double an integer");
graph.RegisterInput(0, new NodeValue<int>("Number", false, 0));
graph.RegisterOutput(0, new NodeValue<int>("Result", false, 0));

var node = graph.AddNode("Double");
if (!graph.TryAddConnection(new NodeConnection(graph.MainInputNodeIndex, 0, node, 0)) ||
    !graph.TryAddConnection(new NodeConnection(node, 0, graph.MainOutputNodeIndex, 0)))
    throw new InvalidOperationException("Could not connect graph");

var session = graph.Build();
try
{
    session.GetInput<int>("Number").Value = 21;
    Console.WriteLine(session.GetOutput<int>("Result").Value); // 42
}
finally
{
    (session as IDisposable)?.Dispose();
}

[GraphImplementation("Example", "Double", "Double an integer")]
public class DoubleNode : IDisposable
{
    [GraphInput<int>(0, "In", false)]
    public NodeValue<int> Input { get; set; } = null!;

    [GraphOutput<int>(0, "Out", false)]
    public NodeValue<int> Output { get; set; } = null!;

    [GraphInitialize]
    public void Initialize() => Input.ValueChangedWithValue += Update;

    private void Update(int value) => Output.Value = value * 2;

    public void Dispose() => Input.ValueChangedWithValue -= Update;
}
```

The implementation needs a public parameterless constructor. Port attributes specify an ID, name, whether multiple connections are allowed, and optionally a default value. The manager assigns the port properties before calling the public parameterless method marked `GraphInitialize`; connections are wired afterwards. Implement node behavior using value change notifications or other application logic.

Alternatively, `manager.Register(assembly)` registers all non-abstract classes in an assembly marked with `GraphImplementation`. Implementation names must be unique within a manager, including across node sets. `InstanceGraphManager` also registers itself with the global object manager on construction.

## Sessions and lifecycle

`NodeCollection.Build()` unpacks the graph and calls its node set's builder. You can also pass an `UnpackedNodeCollection` directly to `manager.Build()`. Each build duplicates the graph data, creates fresh node instances, and wires connections; changes to a session's values do not modify the graph template. Inputs and outputs are accessible by ID or name using `GetInput<T>` and `GetOutput<T>`; `TryGetInput<T>` and `TryGetOutput<T>` look up by name. Use the actual port type for `T`.

If the graph has an `InputEvent` input named `Initialize`, the builder triggers it after wiring connections. Disposing an `InstanceGraphSession` triggers an `InputEvent` input named `Dispose`, disconnects its synchronization handles, and disposes its instance container. Dispose the returned session when finished; `Build()` returns the `INodeRunSession` interface, so cast it to `IDisposable` as shown above.

Graph-level ports whose names start with `G_` share values through the manager: matching outputs publish to the named value and matching inputs follow it across sessions built by that manager. Port types must be compatible. These values remain in the manager after a session is disposed.

## Built-in nodes

Register the built-in implementations explicitly, or scan their assembly. They are registered in the `global` node set and inherit `Start` and `Done` event ports from `StartDoneNode`:

- `LoadOneGraph` loads a runtime graph from `ToLoad`, builds a session, and registers it under `ReferenceName`.
- `LoadGraphList` loads top-level `*.graph` files from `ToLoad`, builds each session, and registers it under the resource path returned by `GetFiles`.
- `UnloadGraph` unregisters an `InstanceGraphSession` by `ReferenceName`.

The loading nodes require `Dispatcher`, `IResource`, `NodePersistence`, and `InstanceGraphManager` services in the global object manager. They cache deserialized graph data and build new sessions on subsequent starts; an empty list is loaded again on the next start. `Done` is triggered after the operation completes.

For graph construction, persistence, and runtime serialization, see the [Graph README](../Meatcorps.Engine.Graph/README.md).

## License

MIT. See [LICENSE](LICENSE).