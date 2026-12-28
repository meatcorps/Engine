using System.Diagnostics;
using System.Net.NetworkInformation;
using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.LifeCycle;

public interface ILifeCycleTaskWatcher
{
    void Shutdown();
    void UnregisterBackgroundService(IBackgroundService backgroundService);
}

public class PrimaryLifeCycleTaskWatcher : ILifeCycleTaskWatcher
{
    private Dictionary<PrimaryLifeCycleTask, int> _tasks = new ();
    private List<PrimaryLifeCycleTask> _runningTasks = new ();
    private List<IBackgroundService> _backgroundServices = new ();
    private Queue<PrimaryLifeCycleTask> _tasksToRemove = new ();
    private Queue<IBackgroundService> _backgroundServicesToRemove = new ();
    private HashSet<IBackgroundService> _initializedBackgroundService = new ();
    private readonly ILogger<PrimaryLifeCycleTaskWatcher> _logging;

    public PrimaryLifeCycleTaskWatcher()
    {
        GlobalObjectManager.ObjectManager.RegisterList<PrimaryLifeCycleTask>();
        _runningTasks = GlobalObjectManager.ObjectManager.GetList<PrimaryLifeCycleTask>()!;
        _backgroundServices = GlobalObjectManager.ObjectManager.GetList<IBackgroundService>()!;
        _logging = LoggingService.GetLogger<PrimaryLifeCycleTaskWatcher>();
        GlobalObjectManager.ObjectManager.Register<ILifeCycleTaskWatcher>(this);
    }

    public Task Run()
    {
        var previousTime = Stopwatch.GetTimestamp();

        while (_runningTasks.Count > 0)
        {
            var currentTime = Stopwatch.GetTimestamp();
            var deltaTime = (float)Stopwatch.GetElapsedTime(previousTime, currentTime).TotalSeconds;
            previousTime = currentTime;
            
            foreach (var backgroundService in _backgroundServices)
            {
                if (!_initializedBackgroundService.Contains(backgroundService))
                {
                    backgroundService.Initialize();
                    _initializedBackgroundService.Add(backgroundService);
                }
            }
            
            var sortNeeded = false;
            foreach (var taskToCheck in _runningTasks)
            {
                if (_tasks.TryGetValue(taskToCheck, out var prio) && prio == taskToCheck.Priority) 
                    continue;
                sortNeeded = true;
                break;
            }
            
            if (sortNeeded)
            {
                _runningTasks.Sort((a, b) => a.Priority.CompareTo(b.Priority));
                foreach (var task in _runningTasks)
                {
                    if (!_tasks.ContainsKey(task))
                    {
                        task.Start();
                        _logging.LogInformation("Started Task {0}", task.GetType().Name);
                    }

                    _tasks[task] = task.Priority;
                }
            }
            
            for (var i = 0; i < _backgroundServices.Count; i++)
                _backgroundServices[i].PreUpdate(deltaTime);
            
            foreach (var task in _runningTasks)
            {
                if (task.Task.IsCompleted)
                {
                    if (task.Task.IsFaulted)
                    {
                        _logging.LogError("Task {0} failed with exception {1}", task.GetType().Name, task.Task.Exception);
                    }
                    
                    if (task.AutoRestart)
                    {
                        task.Start();
                        _logging.LogInformation("Restarted Task {0}", task.GetType().Name);
                    } else 
                        _tasksToRemove.Enqueue(task);
                }
                else
                {
                    task.SyncFrame();
                }
            }

            for (var i = 0; i < _backgroundServices.Count; i++)
                _backgroundServices[i].Update(deltaTime);
                
            for (var i = 0; i < _backgroundServices.Count; i++)
                _backgroundServices[i].LateUpdate(deltaTime);

            while (_tasksToRemove.TryDequeue(out var task))
            {
                if (task is IDisposable disposable)
                    disposable.Dispose();
                _tasks.Remove(task);
                _runningTasks.Remove(task);
            }
            
            while (_backgroundServicesToRemove.TryDequeue(out var backgroundService))
            {
                _initializedBackgroundService.Remove(backgroundService);
                _backgroundServices.Remove(backgroundService);
                
                if (backgroundService is IDisposable disposable)
                    disposable.Dispose();
            }
        }
        
        GlobalObjectManager.ObjectManager.Dispose();
        
        return Task.CompletedTask;
    }

    public void Shutdown()
    {
        foreach (var task in _runningTasks)
            task.Stop();
    }
    
    public void UnregisterBackgroundService(IBackgroundService backgroundService)
    {
        _backgroundServicesToRemove.Enqueue(backgroundService);
    }
}

public abstract class PrimaryLifeCycleTask
{
    public abstract Task Task { get; protected set; }
    public int Priority { get; protected set; }
    public virtual bool AutoRestart { get; protected set; } = false;

    public PrimaryLifeCycleTask()
    {
        GlobalObjectManager.ObjectManager.RegisterList<PrimaryLifeCycleTask>();
        GlobalObjectManager.ObjectManager.Add<PrimaryLifeCycleTask>(this);
    }

    public abstract void Start();

    public virtual void SyncFrame()
    {
    }

    public abstract void Stop();
}