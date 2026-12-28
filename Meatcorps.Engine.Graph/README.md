# Meatcorps.Engine.Graph

`Meatcorps.Engine.Graph` provides a data model for named node graphs with typed ports, validated connections, nested collections, and persistence. It defines interfaces for building runtime sessions; the separate `Meatcorps.Engine.Graph.Instance` project supplies an instance-based implementation.

## Install

```sh
dotnet add package Meatcorps.Engine.Graph --prerelease
```

The project targets .NET 10 and references `Meatcorps.Engine.Core`, MessagePack, and Newtonsoft.Json.

## Create a graph

Register node templates in a `NodeSetCollection`, then add copies of those templates to a `NodeCollection`. Graph inputs and outputs are represented by two reserved nodes.

```csharp
using System;
using Meatcorps.Engine.Graph.Data;

var set = new NodeSetCollection("ExampleSet", "Example node definitions");
set.Register(new Node("PassThrough", "An integer input and output")
    .RegisterInputs((0, new NodeValue<int>("In", false, 0)))
    .RegisterOutputs((0, new NodeValue<int>("Out", false, 0))));

var graph = new NodeCollection(set, "ExampleGraph", "A simple graph");
graph.RegisterInput(0, new NodeValue<int>("Input", false, 0));
graph.RegisterOutput(0, new NodeValue<int>("Output", false, 0));

int nodeId = graph.AddNode("PassThrough");
bool inputConnected = graph.TryAddConnection(
    new NodeConnection(graph.MainInputNodeIndex, 0, nodeId, 0));
bool outputConnected = graph.TryAddConnection(
    new NodeConnection(nodeId, 0, graph.MainOutputNodeIndex, 0));

Console.WriteLine($"Connected: {inputConnected && outputConnected}");
```

`AddNode` returns `-1` if the template is not registered. `TryAddConnection` returns `false` for missing nodes or ports, duplicate connections, incompatible value types, or connections exceeding a port's limit. The `many` argument to `NodeValue<T>` permits multiple connections on that port when `true`; otherwise only one is allowed.

The example defines graph structure only: connections do not themselves implement node behavior. A builder is needed to create a runnable session.

## Values and runtime sessions

`NodeValue<T>` stores a typed value and raises `ValueChanged` and `ValueChangedWithValue` when it changes. `AutoSyncWith` copies and follows another compatible value; dispose the returned handle to unsubscribe. `InputEvent` is available for event-style ports and compares unequal even to another `InputEvent`, allowing repeated assignments to trigger change notifications.

`NodeCollection.Build()` uses the node set's `INodeBuilder` to build an `INodeRunSession`. The Graph project defines these interfaces but does not provide an implementation. The sibling `Meatcorps.Engine.Graph.Instance` project supplies `InstanceGraphManager`, which registers attributed implementation classes and wires their values when building a session. Sessions expose typed inputs and outputs by index or name. Dispose an instance session when finished to release its subscriptions and instances.

## Nested graphs

`PackCollectionToNode()` registers a collection as a reusable node template in its node set. `PackSelectionToNode()` groups selected nodes into a new collection and replaces the selection with a corresponding node. `Unpack()` expands nested collections into an `UnpackedNodeCollection`, which can be passed to a builder or saved in runtime form.

## Persistence

`NodePersistence.SerializeAll(StreamWriter)` writes JSON for collections registered in the global object manager's node sets; `DeserializeAll(StreamReader)` restores them. Register the corresponding node sets and node templates before loading. Collections register themselves with their node set's `CollectionManager`; reset the manager first if replacing existing collections with the same names.

```csharp
using System.IO;
using Meatcorps.Engine.Graph.Services;

var persistence = new NodePersistence();
using (var writer = new StreamWriter("graphs.json"))
    persistence.SerializeAll(writer);

// Node sets and templates must already be registered.
set.CollectionManager.Reset();
using (var reader = new StreamReader("graphs.json"))
    persistence.DeserializeAll(reader);
```

Treat JSON input as trusted: deserialization uses Newtonsoft.Json type-name handling. For runtime data, `SerializeRuntime` and `DeserializeRuntime` use streams and a versioned binary format with MessagePack-encoded port values. Common primitive, date/time, numerics, `PointInt`, and `InputEvent` types are registered by default; call `RegisterValueType<T>(name)` on the persistence instance for additional types before writing or reading runtime data.

## License

MIT. See [LICENSE](LICENSE).
