using System.Text.Json;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Storage.Services;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.Tailer.Application;

namespace Meatcorps.Engine.Tailer.Providers;

public class TailerFileHandler
{
    private readonly HostLifeCycleBase _host;
    private readonly List<string> _recentFiles = new();
    private readonly PersistentDatabase _storage;

    public TailerFileHandler()
    {
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _storage = GlobalObjectManager.ObjectManager.Get<PersistentDatabase>()!;
        if (_storage.TryGetValue("recentFiles", out var value))
        {
            try
            {
                var collection = JsonSerializer.Deserialize<List<string>>((string)value);
                Console.WriteLine(collection);
                if (collection is not null)
                    _recentFiles.AddRange(collection);
            } catch (Exception)
            {
                
            }
        }
    }

    public IEnumerable<string> RecentFiles => _recentFiles;

    public void Open(string location, int lineNumber = -1)
    {
        _recentFiles.Remove(location);
        if (Directory.Exists(location))
            GlobalObjectManager.ObjectManager.Register(new FileBrowser(location));
        else
            TailerApplication.OpenFiles([location], _host, lineNumber);
        
        _recentFiles.Insert(0, location);
        
        if (_recentFiles.Count > 10)
            _recentFiles.RemoveAt(10);
        
        _storage["recentFiles"] = JsonSerializer.Serialize(_recentFiles);
        _storage.Dirty = true;
    }
}