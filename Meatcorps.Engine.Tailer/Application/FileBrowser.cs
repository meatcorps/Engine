using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.Tailer.Providers;
using Prowl.OrigamiUI;
using Prowl.PaperUI;
using Prowl.Vector;

namespace Meatcorps.Engine.Tailer.Application;

public class FileBrowser: DockPanel, IDisposable
{
    private readonly string _location;
    private readonly HostLifeCycleBase _host;
    private readonly LifeCycleStageHandle[] _handles;
    private readonly List<TreeNode> _nodes = new();
    private DockManager _dockManager;
    private bool _running;
    private object _updateLock = new();
    private HashSet<string> _fileNamesActive = new();

    public FileBrowser(string location)
    {
        _location = location;
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _handles =
        [
            _host.Register(DefaultLifeCycleStages.PostInitialization, OnInitialize, 50, "*", true)
        ];
        _running = true;
        _title = $"File Browser: {new DirectoryInfo(_location).Name}";
    }

    private void OnInitialize(float obj)
    {
        _dockManager = GlobalObjectManager.ObjectManager.Get<DockManager>()!;
        _host.ServiceContainer.Get<DockNode>("SideContainer")!.Tabs!.Add(this); 
        _dockManager.OnPanelHidden += OnPanelHidden;
        _dockManager.OnPanelVisible += OnPanelShown;
        Task.Run(MonitorChanges);
    }

    private async Task MonitorChanges()
    {
        while (_running)
        {
            try
            {
                lock (_updateLock)
                {
                    _nodes.Clear();
                }

                Fill(_location, 0);
                await Task.Delay(10000);
            } 
            catch(Exception)
            {
                // Maby network issue?
            }
        }
    }

    private void OnPanelShown(DockPanel obj)
    {
        if (obj is not TailerApplication app)
            return;

        lock (_updateLock)
        {
            foreach (var node in _nodes)
            {
                if (node.Id == app.Location)
                {
                    node.LabelColor = Color.Lime;
                    _fileNamesActive.Add(app.Location);
                    return;
                }
            }
        }
    }

    private void OnPanelHidden(DockPanel obj)
    {
        if (obj is not TailerApplication app)
            return;

        lock (_updateLock)
        {
            foreach (var node in _nodes)
            {
                if (node.Id == app.Location)
                {
                    node.LabelColor = null;
                    _fileNamesActive.Remove(app.Location);
                    return;
                }
            }
        }
    }
    
    private void Fill(string location, int depth)
    {
        var directories = Directory.GetDirectories(location);
        foreach (var directory in directories)
        {
            var node = new TreeNode();
            node.Id = directory;
            node.Label = Path.GetFileName(directory);
            node.Depth = depth;
            node.HasChildren = true;
            lock (_updateLock)
            {
                _nodes.Add(node);
            }
            Fill(directory, depth + 1);
        }
        
        var files = Directory.GetFiles(location);
        foreach (var file in files)
        {
            var node = new TreeNode();
            node.Id = file;
            node.Label = Path.GetFileName(file);
            node.Depth = depth;
            node.LabelColor = _fileNamesActive.Contains(file) ? Color.Lime : null;
            node.HasChildren = false;
            lock (_updateLock)
            {
                _nodes.Add(node);
            }
        }
    }

    public override void OnGUI(Paper paper, float width, float height)
    {
        lock (_updateLock)
        {
            var tree = Origami.Tree(paper, "File Browser", width, height)
                .Nodes(_nodes)
                .OnDoubleClick(OnFileClicked);

            tree.OnRightClick(e =>
            {
                var node = e.Node;
                var pos = paper.PointerPos;

                Origami.ContextMenu(pos.X, pos.Y, menu =>
                {
                    menu.Header(node.Label);
                    menu.Separator();
                    menu.Item("Open", () => Open(node));
                    menu.Item("Search in folder", () => SearchInFolder(node));
                    menu.Item("Search all", () => SearchInFolderAll());
                });
            });
            tree.Show();
            
        }
    }

    private void SearchInFolder(TreeNode node)
    {
        if (!Directory.Exists(node.Id))
            return;
        
        var files = new List<string>();
        foreach (var nodeItem in _nodes)
        {
            if (nodeItem.Id.StartsWith(node.Id) && File.Exists(nodeItem.Id))
                files.Add(nodeItem.Id);
        }
        
        GlobalObjectManager.ObjectManager.Register(new SearchAllFiles(files.ToArray(), $"Search: {new DirectoryInfo(node.Id).Name}"));
    }

    private void SearchInFolderAll()
    {
        var files = new List<string>();
        foreach (var nodeItem in _nodes)
        {
            if (File.Exists(nodeItem.Id))
                files.Add(nodeItem.Id);
        }
        
        GlobalObjectManager.ObjectManager.Register(new SearchAllFiles(files.ToArray(), "Search All Files"));
    }

    private void Open(TreeNode node)
    {
        if (File.Exists(node.Id)) 
            GlobalObjectManager.ObjectManager.Get<TailerFileHandler>()!.Open(node.Id);
    }

    private void OnFileClicked(TreeNodeEvent node)
    {
        if (File.Exists(node.Node.Id)) 
            GlobalObjectManager.ObjectManager.Get<TailerFileHandler>()!.Open(node.Node.Id);
    }

    public override string Title => _title;
    
    private string _title = "File Browser";

    public override void OnClosed()
    {
        base.OnClosed();
        GlobalObjectManager.ObjectManager.Unregister<FileBrowser>();
    }

    public void Dispose()
    {
        
        foreach (var handle in _handles)
        {
            handle.Dispose();
        }

        _dockManager.CloseTab(this);
        _running = false;
    }
}