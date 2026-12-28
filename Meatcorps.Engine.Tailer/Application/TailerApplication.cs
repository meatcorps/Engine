using System.Collections.Concurrent;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Storage.Services;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.Tailer.Extensions;
using Meatcorps.Engine.Tailer.Providers;
using Prowl.OrigamiUI;
using Prowl.PaperUI;
using Silk.NET.Windowing;

namespace Meatcorps.Engine.Tailer.Application;

public sealed class TailerApplication : DockPanel, IDisposable
{
    private int _lineNumber;
    public readonly string Location;
    private readonly LifeCycleStageHandle[] _handles;
    private Paper _paper = null!;
    private CodeEditor _cod;
    private TailerTextStream _watcher;
    private IWindow _window;
    private readonly HostLifeCycleBase _host;
    private float _editorHeight;
    private bool _first = true;
    private TailerFilterProvider? _filterProvider = null;
    
    private readonly ConcurrentQueue<(string content, bool reset)> _pending = new();

    public TailerApplication(string location, int lineNumber = -1)
    {
        _lineNumber = lineNumber;
        Location = location.Trim();
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _dock = GlobalObjectManager.ObjectManager.Get<DockManager>()!;
        _guid = Guid.NewGuid();
        _handles =
        [
            _host.Register(DefaultLifeCycleStages.PostInitialization, Initialize, 50, "*", true),
            _host.Register(DefaultLifeCycleStages.Update, Update, 50, "default", true)
        ];
    }

    private void Initialize(float _)
    {
        _window = _host.ServiceContainer.Get<IWindow>()!;
        _host.ServiceContainer.Get<DockNode>("MainNodeContainer")!.InsertTab(this);
        _paper = GlobalObjectManager.ObjectManager.Get<Paper>()!;
       
        _watcher = new TailerTextStream(Location);
        _cod = TailerLanguage.CreateEditor("");
        _title = new FileInfo(Location).Name;
        _watcher.OnNewContent += (content, reset) =>
        {
            _pending.Enqueue((content, reset));
            _window.ContinueEvents();
        };
        _watcher.Start();
    }
    
    private void Update(float deltaTime)
    {
        if (_pending.IsEmpty)
            return;

        var followTail = _first || IsScrolledToBottom(_editorHeight);

        while (_pending.TryDequeue(out var item))
        {
            if (item.reset)
            {
                _cod.Text = _filterProvider is not null ? _filterProvider.Apply(item.content) : item.content;

                if (_first && _lineNumber > -1)
                {
                    GoToLine(_lineNumber);
                    _lineNumber = -1;
                }
            }
            else
                _cod.AppendText(_filterProvider is not null ? _filterProvider.Apply(item.content) : item.content);
        }

        if (followTail)
            _cod.ScrollToLine(_cod.Document.LineCount - 1);

        _first = false;
    }

    private int? _pendingLine;
    
    public void GoToLine(int lineNumber)
    {
        _pendingLine = lineNumber;
        _window.ContinueEvents();
    }
    
    public int GetVisibleLines(float editorHeight)
    {
        var lineHeight = MathF.Max(1, MathF.Round(_cod.FontSize * _cod.Options.LineHeight));

        var statusHeight = _cod.Options.ShowStatusBar
            ? MathF.Round(MathF.Max(20, _cod.FontSize * 1.6f))
            : 0;

        return Math.Max(1, (int)((editorHeight - statusHeight) / lineHeight));
    }
    
    private bool IsScrolledToBottom(float editorHeight)
    {
        var firstRow = _cod.LineToDisplayRow(_cod.FirstVisibleLine);
        var visibleRows = GetVisibleLines(editorHeight);

        return firstRow + visibleRows >= _cod.DisplayRowCount - 1;
    }

    public string UnfilteredContent => _watcher.Content;

    public override void OnClosed()
    {
        Dispose();
        GlobalObjectManager.ObjectManager.Remove(this);
        base.OnClosed();
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
            handle.Dispose();
        
        _watcher.Dispose();
        _dock.CloseTab(this);
    }

    public override void OnGUI(Paper paper, float width, float height)
    {
        if (_pendingLine is int line && _cod.Document.LineCount >= line)
        {
            Console.WriteLine(line);
            _cod.GoToLine(line);
            _pendingLine = null;
        }
        
        Origami.CodeEditor(_paper, _guid + "A", _cod)
            .Size(width, height - 32)
            .Show();
        _editorHeight = height - 32;
        
        Origami.TextField(_paper, _guid + "B", _filter, SetFilter)
            .Width(width)
            .Height(32)
            .Placeholder("Filter, apply multiple with |. Not cases start with --. Case sensitive start with !!. Press enter to update")
            .CommitOnEnter(true)
            .Show();
    }
    
    private string _filter = "";
    
    public void SetFilter(string filter)
    {
        _filter = filter;
        _filterProvider = filter.Trim() != "" ? new TailerFilterProvider(filter) : null;
        _cod.Text = _filterProvider is not null ? _filterProvider.Apply(_watcher.Content) : _watcher.Content;
    }
    
    public CodeDocument CodeDocument => _cod.Document;

    private string _title = "Tailer";
    private readonly Guid _guid;
    private readonly DockManager _dock;

    public override string Title => _title;

    public static void OpenFiles(string[] obj, HostLifeCycleBase host, int lineNumber = -1)
    {
        var list = GlobalObjectManager.ObjectManager.GetList<TailerApplication>()!;
       
        foreach (var arg in obj)
        {
            if (!File.Exists(arg))
                continue;
            
            if (list.All(x => x.Location != arg.Trim()))
                GlobalObjectManager.ObjectManager.Add(new TailerApplication(arg, lineNumber));
            else
            {
                var app = list.FirstOrDefault(x => x.Location == arg.Trim())!;
                GlobalObjectManager.ObjectManager.Get<DockManager>()!.FocusNode(app);
                app.GoToLine(lineNumber);
            } 
        }
    }
}