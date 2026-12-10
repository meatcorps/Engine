using Meatcorps.Engine.Core.Interfaces.Resource;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Graph.Data;
using Meatcorps.Engine.Graph.InstanceGraph;
using Meatcorps.Engine.Graph.Services;
using Meatcorps.Engine.Jobs;

namespace Meatcorps.Engine.Graph.Instance.Nodes;

public abstract class StartDoneNode: IDisposable
{
    [GraphInput<InputEvent>(0, "Start", false)]
    public NodeValue<InputEvent> Start { get; set; }
    
    [GraphOutput<InputEvent>(0, "Done", false)]
    public NodeValue<InputEvent> Done { get; set; }

    private bool _disposed;
    
    [GraphInitialize]
    public void Initialize()
    {
        Start.ValueChanged += DoStart;
        DoInitialize();
    }

    protected abstract void DoStart();
    
    protected virtual void DoInitialize()
    {

    }

    protected void MarkAsDone()
    {
        Done.Value = default;
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        
        DoDispose();
        
        Start.ValueChanged -= DoStart;
        _disposed = true;
    }
    
    protected virtual void DoDispose()
    {

    }
}

[GraphImplementation("global", nameof(LoadOneGraph), "This will load a single instance graph")]
public class LoadOneGraph: StartDoneNode
{
    [GraphInput<string>(1, "ToLoad", false)]
    public NodeValue<string> ToLoad { get; set; }
    
    [GraphInput<string>(2, "ReferenceName", false)]
    public NodeValue<string> Name { get; set; }

    private UnpackedNodeCollection? _graph = null;
    
    protected override void DoStart()
    {
        if (_graph != null)
        {
            var session = (InstanceGraphSession)GlobalObjectManager.ObjectManager.Get<InstanceGraphManager>()!.Build(_graph);
            GlobalObjectManager.ObjectManager.Register(session, Name.Value);
            MarkAsDone();
            return;
        }
        
        var dispatcher = GlobalObjectManager.ObjectManager.Get<Dispatcher>()!;
        
        dispatcher.Dispatch(() =>
        {
            var resourceLoader = GlobalObjectManager.ObjectManager.Get<IResource>();
            using var byteStream = new MemoryStream(resourceLoader!.LoadBytes(ToLoad.Value));
            return GlobalObjectManager.ObjectManager.Get<NodePersistence>()!.DeserializeRuntime(byteStream);
        }, (result) =>
        {
            var session = (InstanceGraphSession)GlobalObjectManager.ObjectManager.Get<InstanceGraphManager>()!.Build(result);
            GlobalObjectManager.ObjectManager.Register(session, Name.Value);
            _graph = result;
            MarkAsDone();
        });
    }
}

[GraphImplementation("global", nameof(LoadGraphList), "This will load a multiple graphs based on folder")]
public class LoadGraphList : StartDoneNode
{
    [GraphInput<string>(1, "ToLoad", false)]
    public NodeValue<string> ToLoad { get; set; }

    private List<(string, UnpackedNodeCollection)> _files = new List<(string, UnpackedNodeCollection)>();

    protected override void DoStart()
    {
        if (_files.Count > 0)
        {
            LoadAll(_files);
            return;
        }

        var dispatcher = GlobalObjectManager.ObjectManager.Get<Dispatcher>()!;
        var resourceLoader = GlobalObjectManager.ObjectManager.Get<IResource>();
        var serService = GlobalObjectManager.ObjectManager.Get<NodePersistence>()!;

        dispatcher.Dispatch(
            () =>
            {
                var list = new List<(string, UnpackedNodeCollection)>();
                foreach (var item in resourceLoader!.GetFiles(ToLoad.Value, "*.graph",
                             SearchOption.TopDirectoryOnly))
                {
                    using var byteStream = new MemoryStream(resourceLoader!.LoadBytes(item));
                    list.Add((item, serService.DeserializeRuntime(byteStream)));
                }

                return list;
            },
            LoadAll);
    }

    private void LoadAll(List<(string, UnpackedNodeCollection)> files)
    {
        if (_files.Count == 0)
            _files.AddRange(files);

        var graphManager = GlobalObjectManager.ObjectManager.Get<InstanceGraphManager>()!;
        foreach (var item in files)
        {
            var session = (InstanceGraphSession)graphManager.Build(item.Item2);
            GlobalObjectManager.ObjectManager.Register(session, item.Item1);
        }
        MarkAsDone();
    }
}

[GraphImplementation("global", nameof(UnloadGraph), "This will unload a graph")]
public class UnloadGraph : StartDoneNode
{
    [GraphInput<string>(1, "ReferenceName", false)]
    public NodeValue<string> Name = new NodeValue<string>();

    protected override void DoStart()
    {
        GlobalObjectManager.ObjectManager.Unregister<InstanceGraphSession>(Name.Value);
        MarkAsDone();
    }
}


