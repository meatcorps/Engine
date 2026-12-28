using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Prowl.OrigamiUI;
using Prowl.PaperUI;
using Prowl.Vector;
using Silk.NET.Windowing;

namespace Meatcorps.Engine.Tailer.Application;

public class DockManager: IDisposable
{
    private DockSpace _dockSpace;
    private readonly HostLifeCycleBase _host;
    private readonly LifeCycleStageHandle[] _handles;
    private DockNode _items;
    private Paper _paper;
    private IWindow _window;
    private DockNode _mainContainer;

    public event Action<DockPanel>? OnPanelVisible;
    public event Action<DockPanel>? OnPanelHidden;
    
    private List<IMenubar> _menus { get; } = new();

    public DockManager()
    {
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _handles =
        [
            _host.Register(DefaultLifeCycleStages.PostInitialization, OnInitialize, 15, "*", true),
            _host.Register(DefaultLifeCycleStages.Render, OnRender, 50, "default", true)
        ];
    }

    public void FocusNode(DockPanel node)
    {
        SetNodeActiveNode(_mainContainer, node);
    }
    
    public void RegisterMenubar(IMenubar menu)
    {
        _menus.Add(menu);
        _menus.Sort((a, b) => a.Order.CompareTo(b.Order));
    }
    
    public void UnregisterMenubar(IMenubar menu)
    {
        _menus.Remove(menu);
    }

    private void SetNodeActiveNode(DockNode? container, DockPanel node)
    {
        if (container == null)
            return;

        if (container.IsLeaf)
        {
            var index = 0;
            foreach (var dock in container.Tabs!)
            {
                if (dock == node)
                {
                    container.ActiveTabIndex = index;
                    break;
                }
                index++;
            }
            return;
        }
        
        SetNodeActiveNode(container.ChildA, node);
        SetNodeActiveNode(container.ChildB, node);
    }

    public void CloseTab(DockPanel node)
    {
        CloseTab(_mainContainer, node);
    }
    
    private void CloseTab(DockNode? container, DockPanel node)
    {
        if (container == null)
            return;
        
        if (container.IsLeaf)
        {
            var index = 0;
            var foundIndex = -1;
            foreach (var dock in container.Tabs!)
            {
                if (dock == node)
                {
                    foundIndex = index;
                    break;
                }
                index++;
            }

            if (foundIndex != -1)
                container.RemoveTab(foundIndex);
            
            return;
        }
        
        CloseTab(container.ChildA, node);
        CloseTab(container.ChildB, node);
    }
    
    private HashSet<DockPanel> _visiblePanels = new();
    private HashSet<DockPanel> _currentPanels = new();

    private void CollectVisiblePanels(DockNode? node)
    {
        if (node == null)
            return;

        if (node.IsLeaf)
        {
            if ((uint)node.ActiveTabIndex < (uint)node.Tabs!.Count)
                _currentPanels.Add(node.Tabs[node.ActiveTabIndex]);

            return;
        }

        CollectVisiblePanels(node.ChildA);
        CollectVisiblePanels(node.ChildB);
    }

    private void UpdateVisibility()
    {
        _currentPanels.Clear();

        CollectVisiblePanels(_dockSpace.Root);

        foreach (var window in _dockSpace.FloatingWindows)
            CollectVisiblePanels(window.Node);

        foreach (var panel in _currentPanels)
            if (!_visiblePanels.Contains(panel))
                OnPanelVisible?.Invoke(panel);

        foreach (var panel in _visiblePanels)
            if (!_currentPanels.Contains(panel))
                OnPanelHidden?.Invoke(panel);

        (_visiblePanels, _currentPanels) = (_currentPanels, _visiblePanels);
    }

    private void OnInitialize(float obj)
    {
        _mainContainer = SetupMainContainer();
        _paper = GlobalObjectManager.ObjectManager.Get<Paper>()!;
        _dockSpace = new DockSpace(_mainContainer);
        _host.ServiceContainer.Register(_dockSpace);
        _window = _host.ServiceContainer.Get<IWindow>()!;
    }

    protected virtual DockNode SetupMainContainer()
    {
        var items = DockNode.Leaf();
        var sideContainer = DockNode.Leaf();
        var mainContainer = DockNode.Split(SplitDirection.Horizontal, 0.25f, sideContainer, items);
        _host.ServiceContainer.Register(items, "MainNodeContainer");
        _host.ServiceContainer.Register(sideContainer, "SideContainer");
        return mainContainer;
    }
    
    public void AddFloatingPanel(DockPanel panel, Float2 size, Float2? position = null)
    {
        if (!position.HasValue)
        {
            var windowSize = new Float2(_window.Size.X, _window.Size.Y);
            position = new Float2(windowSize.X / 2 - size.X / 2, windowSize.Y / 2 - size.Y / 2);
        }

        var leaf = DockNode.Leaf([panel]);
        _dockSpace.FloatingWindows.Add(new FloatingWindow(leaf, position.Value, size));
        leaf.ActiveTabIndex = 0;
    }
    
    public void RemoveFloatingPanel(DockPanel panel)
    {
        FloatingWindow? window = null;
      
        foreach (var floatingWindow in _dockSpace.FloatingWindows)
        {
            if (floatingWindow.Node.Tabs!.Contains(panel))
            {       
                window = floatingWindow;
                break;
            }
        }
        
        if (window != null)
            _dockSpace.FloatingWindows.Remove(window);
    }

    private void OnRender(float obj)
    {
        if (_dockSpace.Root != _mainContainer)
            _dockSpace.Root = _mainContainer;

        var offset = 0;
        if (_menus.Any())
        {
            offset += 32;
            var menu = Origami.MenuBar(_paper, "main-menu-bar");

            foreach (var menubar in _menus)
            {
                menu.Menu(menubar.Title, menubar.Draw);
            }

            menu.Height(32);
            menu.Show();
        }

        _dockSpace.Draw(
            _paper,
            0,
            offset,
            _window.Size.X,
            _window.Size.Y - offset
        );
        
        UpdateVisibility();
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
        {
            handle.Dispose();
        }
    }
}