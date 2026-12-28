using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.Tailer.Providers;
using Prowl.OrigamiUI;

namespace Meatcorps.Engine.Tailer.Application.Menu;

public class FileMenu: IMenubar, IDisposable
{
    private readonly DockManager _dock;
    private readonly List<TailerApplication> _currentFiles;
    private readonly TailerFileHandler _fileHandler;

    public FileMenu()
    {
        _dock = GlobalObjectManager.ObjectManager.Get<DockManager>()!;
        _dock.RegisterMenubar(this);
        _currentFiles = GlobalObjectManager.ObjectManager.GetList<TailerApplication>()!;
        _fileHandler = GlobalObjectManager.ObjectManager.Get<TailerFileHandler>()!;
    }

    public string Title => "File";
    
    public void Draw(ContextBuilder m)
    {
        m.Item("Open", OnOpen);
        m.Item("Open Folder", OnOpenFolder);
        m.Item("Close all", OnCloseAll);
        m.Submenu("Recent", mR =>
        {
            var total = 0;
            foreach (var file in _fileHandler.RecentFiles)
            {
                total++;
                mR.Item(file, () => _fileHandler.Open(file));
            }
            
            if (total == 0)
            {
                mR.Item("No recent files", () => { }, false);
            }
        });
        m.Item("Exit", OnClose);
    }

    private void OnOpenFolder()
    {
        Origami.OpenFileDialog(FileDialogMode.SelectFolder, OnComplete);
    }

    private void OnCloseAll()
    {
        foreach (var file in _currentFiles.ToArray())
        {
            file.OnClosed();
        }
    }

    private void OnOpen()
    {
        Origami.OpenFileDialog(FileDialogMode.Open, OnComplete);
    }

    private void OnComplete(string? obj)
    {
        if (obj is null)
            return;
        var fileHandler = GlobalObjectManager.ObjectManager.Get<TailerFileHandler>()!;
        fileHandler.Open(obj);
    }

    private void OnClose()
    {
        GlobalObjectManager.ObjectManager.Get<PrimaryLifeCycleTaskWatcher>()!.Shutdown();
    }

    public int Order => int.MinValue;
    
    
    public void Dispose()
    {
        _dock.UnregisterMenubar(this);
    }
}