namespace Meatcorps.Engine.LifeCycle.Data;

public record LifeCycleStageTask
{
    public Action<float> Task { get; init; }
    public int Priority { get; init; }
    public bool Enabled { get; set; }
    public string Profile { get; init; }
}

public class LifeCycleStageTaskCollection
{
    private List<LifeCycleStageTask> _tasks = new();
    private Queue<LifeCycleStageTask> _toAdd = new();
    private Queue<LifeCycleStageTask> _toRemove = new();
    private bool _reOrderNeeded = false;
    public string Profile { get; set; } = "default";
    public bool AutoRunOnRegister { get; set; }

    public LifeCycleStageTask Add(Action<float> item, int priority, string profile, bool enabled = true)
    {
        var task = new LifeCycleStageTask { Task = item, Priority = priority, Enabled = enabled, Profile = profile };
        
        if (AutoRunOnRegister)
            task.Task(0);

        _toAdd.Enqueue(task);
        _reOrderNeeded = true;
        return task;
    }

    public void SetEnabled(Action<float> task, bool to)
    {
        foreach (var lifeCycleStageTask in _tasks)
        {
            if (lifeCycleStageTask.Task == task)
                lifeCycleStageTask.Enabled = to;
        }
    }
    
    private void ReOrder()
    {
        _tasks.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        _reOrderNeeded = false;
    }
    
    public void Remove(Action<float> item)
    {
        for (var i = 0; i < _tasks.Count; i++)
        {
            if (_tasks[i].Task == item)
            {
                _toRemove.Enqueue(_tasks[i]);
                break;
            }
        }
    }
    
    public void Remove(LifeCycleStageTask item)
    {
        _toRemove.Enqueue(item);
    }

    private void MutateCheck()
    {
        _reOrderNeeded = _toAdd.Count > 0;
        
        while (_toAdd.TryDequeue(out var task))
            _tasks.Add(task);

        while (_toRemove.TryDequeue(out var task))
            _tasks.Remove(task);
        
        if (_reOrderNeeded)
            ReOrder();
    }

    public void ExecuteForward(float deltaTime)
    {
        MutateCheck();

        foreach (var lifeCycleStageTask in _tasks)
        {
            if (lifeCycleStageTask.Enabled && (lifeCycleStageTask.Profile == Profile || lifeCycleStageTask.Profile == "*"))
                lifeCycleStageTask.Task(deltaTime);
        }
    }

    public void ExecuteBackward(float deltaTime)
    {
        MutateCheck();

        for (var i = _tasks.Count - 1; i >= 0; i--)
        {
            var lifeCycleStageTask = _tasks[i];
            if (lifeCycleStageTask.Enabled && (lifeCycleStageTask.Profile == Profile || lifeCycleStageTask.Profile == "*"))
                lifeCycleStageTask.Task(deltaTime);
        }
    }
}

public static class DefaultLifeCycleStages
{
    public const string PreInitialization = nameof(PreInitialization);
    public const string PostInitialization = nameof(PostInitialization);
    public const string BeforeUpdate = nameof(BeforeUpdate);
    public const string PreUpdate = nameof(PreUpdate);
    public const string Update = nameof(Update);
    public const string LateUpdate = nameof(LateUpdate);
    public const string FixedUpdate = nameof(FixedUpdate);
    public const string AfterUpdate = nameof(AfterUpdate);
    public const string PreRender = nameof(PreRender);
    public const string Render = nameof(Render);
    public const string PostRender = nameof(PostRender);
    public const string PreClosing = nameof(PreClosing);
    public const string AfterClosing = nameof(AfterClosing);

    public static IEnumerable<string> All()
    {
        yield return PreInitialization;
        yield return PostInitialization;
        yield return BeforeUpdate;
        yield return PreUpdate;
        yield return Update;
        yield return LateUpdate;
        yield return FixedUpdate;
        yield return AfterUpdate;
        yield return PreRender;
        yield return Render;
        yield return PostRender;
        yield return PreClosing;
        yield return AfterClosing;
    }
}