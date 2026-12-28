using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Silk.NET.Windowing;

namespace Meatcorps.Engine.Tailer.Providers;

public class TailerFileDropProvider
{
    private readonly HostLifeCycleBase _host;
    private readonly LifeCycleStageHandle[] _handles;

    public TailerFileDropProvider()
    {
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _handles =
        [
            _host.Register(DefaultLifeCycleStages.PostInitialization, Initialize, 10, "*", true),
            _host.Register(DefaultLifeCycleStages.PreClosing, Closing, 10, "*", true),
        ];
    }

    private void Initialize(float obj)
    {
        _host.ServiceContainer.Get<IWindow>()!.FileDrop += OnFileDrop; 
    }

    private void Closing(float obj)
    {
        _host.ServiceContainer.Get<IWindow>()!.FileDrop -= OnFileDrop;
    }

    private void OnFileDrop(string[] obj)
    {
        var fileHandler = GlobalObjectManager.ObjectManager.Get<TailerFileHandler>()!;
        foreach (var dir in obj)
            fileHandler.Open(dir);
    }
}