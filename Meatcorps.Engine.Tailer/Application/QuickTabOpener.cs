using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Prowl.OrigamiUI;
using Prowl.PaperUI;
using Prowl.PaperUI.LayoutEngine;
using Prowl.Vector;
using Silk.NET.Input;
using Silk.NET.Windowing;

namespace Meatcorps.Engine.Tailer.Application;

public class QuickTabOpener: DockPanel, IDisposable
{
    private readonly HostLifeCycleBase _host;
    private readonly LifeCycleStageHandle[] _handles;
    private DockManager _dockManager;
    private DateTime? _lastTrigger = null;
    private IInputContext _input;
    private bool _showing;
    private int _selectedRow;
    private bool _requestFocusTextField;
    private List<TailerApplication> _currentFiles;
    private IWindow _window;
    private string _filter = string.Empty;
    private bool _requestFocus;

    public QuickTabOpener()
    {
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        
        _handles =
        [
            _host.Register(DefaultLifeCycleStages.PostInitialization, OnInitialize, 50, "*", true),
            _host.Register(DefaultLifeCycleStages.Update, OnUpdate, 50, "*", true)
        ];
    }

    private void OnUpdate(float obj)
    {
        if (_lastTrigger.HasValue && DateTime.Now - _lastTrigger.Value > TimeSpan.FromSeconds(1))
        {
            _lastTrigger = null;
            return;
        }
    }

    private void OnInitialize(float obj)
    {
        _dockManager = GlobalObjectManager.ObjectManager.Get<DockManager>()!;
        _input = _host.ServiceContainer.Get<IInputContext>()!;
        _currentFiles = GlobalObjectManager.ObjectManager.GetList<TailerApplication>()!;
        _window = _host.ServiceContainer.Get<IWindow>()!;
        _input.Keyboards[0].KeyUp += OnKeyUp;
        _input.Keyboards[0].KeyDown += OnKeyDown;
    }

    private void OnKeyDown(IKeyboard arg1, Key arg2, int arg3)
    {
        if (!_showing)
            return;
        
        if (arg2 is Key.Down or Key.Up)
            _requestFocus = true;
    }

    private void OnKeyUp(IKeyboard arg1, Key arg2, int arg3)
    {
        if (arg2 == Key.Escape && _showing)
            _dockManager.RemoveFloatingPanel(this);

        if (arg2 != Key.ShiftLeft)
            return;
        
        if (!_lastTrigger.HasValue)
        {
            _lastTrigger = DateTime.Now;
        }
        else
        {
            if (DateTime.Now - _lastTrigger.Value < TimeSpan.FromSeconds(1))
            {
                _lastTrigger = null;
                _dockManager.AddFloatingPanel(this, new Float2(_window.Size.X * 0.75f, 300));
                _showing = true;
            }
        }
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
        {
            handle.Dispose();
        }
    }

    public override void OnGUI(Paper paper, float width, float height)
    {
        _showing = true;
        var ink = Color.White;
        Origami.TextField(paper, "quick-filter", _filter, SetFilter).AutoFocus().Show();
        
        if (_requestFocusTextField)
        {
            var parent = paper.CurrentParent;
            var tableHandle = new ElementHandle(paper, parent.Data.ChildIndices[^1]);

            paper.SetFocus(tableHandle);
            _requestFocusTextField = false;
        }
        
        Origami.ScrollView(paper, "test-scroll", width, height)
            .Body(() =>
            {
                var table = Origami.Table(paper, "assets-table", _selectedRow, i => _selectedRow = i)
                    .Column("Name", flex: 1f)
                    .Column("Location", flex: 3f)
                    .Column("Lines", flex: 1f);

                foreach (var location in _currentFiles)
                {
                    if (location.Location.Contains(_filter, StringComparison.OrdinalIgnoreCase))
                        table.Row().Cell(location.Title, ink).Cell(location.Location, ink).CellRight(location.CodeDocument.LineCount.ToString(), ink);
                }

                table.OnRowActivate(OnActivate);
                
                table.Show();
                
                if (_requestFocus)
                {
                    var parent = paper.CurrentParent;
                    var tableHandle = new ElementHandle(paper, parent.Data.ChildIndices[^1]);

                    paper.SetFocus(tableHandle);
                    _requestFocus = false;
                }
            });
    }

    private void SetFilter(string filter)
    {
        _filter = filter;
    }

    private void OnActivate(int obj)
    {
        _dockManager.FocusNode(_currentFiles[obj]);
        _dockManager.RemoveFloatingPanel(this);
    }

    public override void OnClosed()
    {
        _showing = false;
        base.OnClosed();
    }

    public override string Title => "QuickTabOpener";
}