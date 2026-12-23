using Meatcorps.Engine.Core.Interfaces.Config;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle.Config;
using Meatcorps.Engine.LifeCycle.Data;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.LifeCycle;

public abstract class HostLifeCycleBase: PrimaryLifeCycleTask, IConfigChangeTracker
{
    public readonly IHostConfig Config;
    public override Task Task { get; protected set; }
    public ObjectManager ServiceContainer = new ObjectManager();
    
    protected Dictionary<string, LifeCycleStageTaskCollection> Stages = new Dictionary<string, LifeCycleStageTaskCollection>();
    private string _profile = "default";

    public HostLifeCycleBase(IHostConfig config, string name = "default")
    {
        Config = config;
        Priority = 50; 
        Logger = LoggingService.GetLogger<HostLifeCycleBase>();
        GlobalObjectManager.ObjectManager.Register(this, name);
        GlobalObjectManager.ObjectManager.Register(ServiceContainer, name);
        GlobalObjectManager.ObjectManager.Add<IConfigChangeTracker>(this);
        
        foreach (var stage in DefaultLifeCycleStages.All())
            Stages[stage] = ServiceContainer.Register(new LifeCycleStageTaskCollection(), stage);

        foreach (var stage in AdditionalStageNames)
            Stages[stage] = ServiceContainer.Register(new LifeCycleStageTaskCollection(), stage);
    }

    public ILogger<HostLifeCycleBase> Logger { get; private set; }

    public virtual IEnumerable<string> AdditionalStageNames => [];
    
    public LifeCycleStageHandle Register(string stage, Action<float> stageRunner, int priority, string profile, bool enabled)
    {
        if (!Stages.TryGetValue(stage, out var stageCollection))
            throw new ArgumentException($"Stage {stage} does not exist");

        return new LifeCycleStageHandle(stageCollection, stageRunner, priority, profile, enabled);
    }
    
    public override void Start()
    {
        
    }

    public override void Stop()
    {
        AutoRestart = false;
    }

    public string Profile
    {
        get => _profile;
        set
        {
            if (_profile == value)
                return;
            _profile = value;
            
            Logger?.LogInformation($"Profile changed to {value}");
            
            foreach (var stage in Stages.Values)
                stage.Profile = value;
        }
    }

    public virtual void ConfigChanged(string group, string key, object value)
    {
        
    }
}

public struct LifeCycleStageHandle: IDisposable
{
    private LifeCycleStageTaskCollection _stageCollection;
    private LifeCycleStageTask _task;
    
    public LifeCycleStageHandle(LifeCycleStageTaskCollection stageCollection, Action<float> stageRunner, int priority, string profile, bool enabled)
    {
        _stageCollection = stageCollection;
        _task = _stageCollection.Add(stageRunner, priority, profile, enabled);
    }
    
    public void SetEnabled(bool enabled)
    {
        _task.Enabled = enabled;
    }

    public void Dispose()
    {
        _stageCollection.Remove(_task);
    }
}
