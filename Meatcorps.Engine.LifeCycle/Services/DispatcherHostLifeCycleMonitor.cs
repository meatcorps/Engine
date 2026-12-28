using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.LifeCycle.Interfaces;

namespace Meatcorps.Engine.LifeCycle.Services;

public class DispatcherHostLifeCycleMonitor: PrimaryLifeCycleTask
{
    private readonly string _loadProfile;
    private string _previousProfile;
    private TaskCompletionSource _task = new TaskCompletionSource();
    private Dispatcher _dispatcher;
    private HostLifeCycleBase _host;
    public override Task Task { get; protected set; }
    public bool TakeOverByLoad { get; set; }
    private bool _isLoading;
    private LifeCycleStageHandle _handle;

    public DispatcherHostLifeCycleMonitor(string loadProfile)
    {
        _loadProfile = loadProfile;
    }
    
    public override void Start()
    {
        _task = new TaskCompletionSource();
        Task = _task.Task;
        _dispatcher = GlobalObjectManager.ObjectManager.Get<Dispatcher>()!;
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _handle = _host.Register(DefaultLifeCycleStages.PostInitialization, InvokeAfterInitialize, 2, "*", true);
    }

    private void InvokeAfterInitialize(float _)
    {
        _previousProfile = _host.Profile;
        _host.Profile = _loadProfile;
        TakeOverByLoad = false;
        _isLoading = true;
        
        _dispatcher.MarkReady();
        foreach (var afterInitialize in GlobalObjectManager.ObjectManager.GetList<IAfterInitialize>()!)
        {
            afterInitialize.LoadDispatch(_dispatcher);
        }
    }

    public override void SyncFrame()
    {
        if (TakeOverByLoad && _dispatcher.HasTasks && _host.Profile != _loadProfile)
        {
            _previousProfile = _host.Profile;
            _host.Profile = _loadProfile;
            TakeOverByLoad = false;
            _isLoading = true;
        }
        if (!_dispatcher.HasTasks && _isLoading)
        {
            _host.Profile = _previousProfile;
            _isLoading = false;
        }
        base.SyncFrame();
    }

    public override void Stop()
    {
        AutoRestart = false;
        _task.SetResult();
        _handle.Dispose();
    }
}