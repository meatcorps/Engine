using System.Drawing;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.Tailer.Providers;
using Prowl.OrigamiUI;
using Prowl.PaperUI;

namespace Meatcorps.Engine.Tailer.Application;

public class SearchAllFiles: DockPanel, IDisposable
{
    private readonly string[] _files;
    private Dictionary<string, (int, List<TailerFilterProvider.LineMatch>)> _matches = new();
    private readonly List<TailerApplication> _currentOpenFiles;
    private TailerFilterProvider _searchProvider;
    private object _lock = new();
    private volatile bool _searching = false;
    private string _currentFile = string.Empty;
    private string _searchContent = string.Empty;
    private CancellationTokenSource _cancellationTokenSource = new();
    private Task _searchTask = Task.CompletedTask;
    private volatile bool _blockSearch = false;
    private string _searchContentExt = ".log;.txt";
    private readonly HostLifeCycleBase _host;
    private readonly string _title;

    public SearchAllFiles(string[] files, string title)
    {
        _files = files;
        _title = title;
        _currentOpenFiles = GlobalObjectManager.ObjectManager.GetList<TailerApplication>()!;
        _searchProvider = new TailerFilterProvider(string.Empty);
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _host.ServiceContainer.Get<DockNode>("MainNodeContainer")!.InsertTab(this);
    }

    private async Task Search()
    {
        _matches.Clear();
        _searching = true;
        var ext = _searchContentExt.Split(";").Select(x => x.Trim()).ToArray();
        
        foreach (var file in _files)
        {
            var hasExtension = ext.Any(x => file.EndsWith(x, StringComparison.OrdinalIgnoreCase));
            
            if (!hasExtension)
                continue;
            
            lock (_lock)
            {
                _currentFile = file;
            }

            var content = string.Empty;
            foreach (var tailerApplication in _currentOpenFiles)
            {
                if (tailerApplication.Location == file)
                {
                    content = tailerApplication.UnfilteredContent;
                    break;
                }
            }
            
            if (content == string.Empty)
                content = await File.ReadAllTextAsync(file, _cancellationTokenSource.Token);

            if (_cancellationTokenSource.IsCancellationRequested)
                return;
            
            lock (_lock)
            {
                _matches[file] = (0, _searchProvider.ApplyLines(content));
            }
        }
        
        _searching = false;
    } 
    
    public override void OnGUI(Paper paper, float width, float height)
    {
        var ink = Color.White;
        Origami.TextField(paper, "SEARCH_FIELD_EXT", _searchContentExt, t => _searchContentExt = t)
            .Placeholder("extension")
            .ReadOnly(_blockSearch)
            .Show();
        Origami.TextField(paper, "SEARCH_FIELD", _searchContent, SetSearchContent)
            .Placeholder("Filter, apply multiple with |. Not cases start with --. Case sensitive start with !!. Press enter to update")
            .ReadOnly(_blockSearch)
            .CommitOnEnter()
            .Show();
        
        Origami.ScrollView(paper, "test-scroll", width, height - 64)
            .Body(() =>
            {
                var groups = Origami.Accordion(paper, "SEARCH_RESULT_");
                foreach (var matchGroup in _matches)
                {
                    var group = matchGroup.Value;
                    groups.Section("SEARCH_RESULT_" + matchGroup.Key, $"{matchGroup.Key} ({matchGroup.Value.Item2.Count})", () =>
                    {
                        var table = Origami.Table(paper, "SEARCH_RESULT_TABLE_" + matchGroup.Key, group.Item1, i => group.Item1 = i)
                            .Column("Line", flex: 1f)
                            .Column("Content", flex: 4f);
                    
                        foreach (var match in matchGroup.Value.Item2)
                            table.Row().Cell(match.LineNumber.ToString(), ink).Cell(match.Text.ToString(), ink);
                    
                        table.OnRowActivate(item =>
                        {
                            GlobalObjectManager.ObjectManager.Get<TailerFileHandler>()!.Open(matchGroup.Key, matchGroup.Value.Item2[item].LineNumber); 
                        });
                        table.Show();
                    });
                }
                groups.Show();
            });
    }


    private void SetSearchContent(string s)
    {
        _searchContent = s;
        if (!_searchTask.IsCompleted)
        {
            _cancellationTokenSource.Cancel();
            Task.Run(async () =>
            {
                _blockSearch = true;
                await _searchTask;
                _searchProvider = new TailerFilterProvider(_searchContent);
                _cancellationTokenSource = new();
                _searchTask = Task.Run(Search);
                _blockSearch = false;
            });
            return;
        }
        _searchProvider = new TailerFilterProvider(_searchContent);
        _searchTask = Task.Run(Search);
    }

    public override string Title => _title;

    public void Dispose()
    {
        _cancellationTokenSource.Cancel();
        _cancellationTokenSource.Dispose();
        _searchTask.Dispose();
        GlobalObjectManager.ObjectManager.Get<DockManager>()!.CloseTab(this);
    }
}