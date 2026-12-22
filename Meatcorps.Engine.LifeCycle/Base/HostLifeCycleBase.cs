using Meatcorps.Engine.Core.Interfaces.Config;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle.Config;
using Meatcorps.Engine.LifeCycle.Data;

namespace Meatcorps.Engine.LifeCycle;

public abstract class HostLifeCycleBase: PrimaryLifeCycleTask
{
    public readonly IHostConfig Config;
    public override Task Task { get; protected set; }
    public ObjectManager ServiceContainer = new ObjectManager();
    
    protected Dictionary<string, LifeCycleStageTaskCollection> Stages = new Dictionary<string, LifeCycleStageTaskCollection>();

    public HostLifeCycleBase(IHostConfig config, string name = "default")
    {
        Config = config;
        GlobalObjectManager.ObjectManager.Register(this, name);
        GlobalObjectManager.ObjectManager.Register(ServiceContainer, name);
        
        foreach (var stage in DefaultLifeCycleStages.All())
            Stages[stage] = ServiceContainer.Register(new LifeCycleStageTaskCollection(), stage);

        foreach (var stage in AdditionalStageNames)
            Stages[stage] = ServiceContainer.Register(new LifeCycleStageTaskCollection(), stage);
    }
    
    public virtual IEnumerable<string> AdditionalStageNames => [];
    
    public LifeCycleStageHandle Register(string stage, Action<float> stageRunner, int priority, bool enabled)
    {
        if (!Stages.TryGetValue(stage, out var stageCollection))
            throw new ArgumentException($"Stage {stage} does not exist");

        return new LifeCycleStageHandle(stageCollection, stageRunner, priority, enabled);
    }
    
    public override void Start()
    {
        
    }

    public override void Stop()
    {
        AutoRestart = false;
    }
}

public struct LifeCycleStageHandle: IDisposable
{
    private LifeCycleStageTaskCollection _stageCollection;
    private LifeCycleStageTask _task;
    
    public LifeCycleStageHandle(LifeCycleStageTaskCollection stageCollection, Action<float> stageRunner, int priority, bool enabled)
    {
        _stageCollection = stageCollection;
        _task = _stageCollection.Add(stageRunner, priority, enabled);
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
