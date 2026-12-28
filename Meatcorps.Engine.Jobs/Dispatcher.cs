using System.Collections.Concurrent;
using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.Jobs;

/// <summary>
/// Coordinates execution of background work and deferred completion callbacks for the engine update cycle.
/// </summary>
/// <remarks>
/// The dispatcher is registered as a background service and can be resolved through the global object manager.
/// Work submitted after the dispatcher is ready is executed on a background task, while its completion callback is queued for execution during the main update flow.
/// Work submitted before the dispatcher is ready is executed synchronously on the calling thread, followed immediately by its completion callback.
/// The dispatcher maintains task progress state based on the number of submitted tasks and completed callbacks.
/// </remarks>
public class Dispatcher : IBackgroundService
{
    private volatile bool _ready;
    private List<(Task, Action)> _currentTasks = new();
    private readonly ILogger<Dispatcher> _logger;

    private readonly ConcurrentQueue<Tuple<Action, TaskCompletionSource>> _mainTaskRunner = new();
    
    /// <summary>
    /// Gets the total number of tasks dispatched for the active batch.
    /// </summary>
    public int TotalTasks { get; private set; }

    /// <summary>
    /// Gets the number of dispatched tasks that have completed in the current batch.
    /// </summary>
    public int TotalTasksCompleted { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the dispatcher has any tracked tasks.
    /// </summary>
    public bool HasTasks => TotalTasks > 0;

    /// <summary>
    /// Gets the current completion progress of tracked tasks as a value from 0 to 1.
    /// </summary>
    public float Progress => TotalTasksCompleted == 0 ? 0 : TotalTasksCompleted / (float)TotalTasks;

    private object _lock = new();

    /// <summary>
    /// Initializes a new dispatcher, registers it as a background service with the global object manager,
    /// registers the dispatcher instance for direct lookup, and creates its typed logger.
    /// </summary>
    public Dispatcher()
    {
        GlobalObjectManager.ObjectManager.Add<IBackgroundService>(this);
        GlobalObjectManager.ObjectManager.Register(this);
        _logger = LoggingService.GetLogger<Dispatcher>();
    }

    /// <summary>
    /// Marks the dispatcher as ready to process newly submitted work through its background dispatch flow.
    /// </summary>
    public void MarkReady()
    {
        _ready = true;
    }

    /// <summary>
    /// Dispatches a background task with a main-thread completion callback.
    /// Before the dispatcher is ready, both actions execute synchronously
    /// on the calling thread.
    /// </summary>
    /// <param name="threadTask">The function to execute as the dispatched work.</param>
    /// <param name="onComplete">The callback to invoke with the result of the dispatched work when it completes on the main-thread.</param>
    /// <typeparam name="T">The type of result produced by the dispatched work.</typeparam>
    /// <returns>
    /// The background task. Completion of this task does not guarantee
    /// that the main-thread completion callback has been executed.
    /// </returns>
    public Task<T> DispatchAsync<T>(Func<T> threadTask, Action<T> onComplete)
    {
        if (!_ready)
        {
            var result = threadTask();
            onComplete(result);
            return Task.FromResult(result);
        }

        var task = Task.Run(threadTask);

        lock (_lock)
        {
            _currentTasks.Add((task, () => onComplete(task.Result)));
            TotalTasks++;
        }

        return task;
    }
    
    public Task<T> DispatchAsync<T>(Task<T> threadTask, Action<T> onComplete)
    {
        if (!_ready)
        {
            throw new InvalidOperationException("Dispatcher is not ready.");
        }

        lock (_lock)
        {
            _currentTasks.Add((threadTask, () => onComplete(threadTask.Result)));
            TotalTasks++;
        }

        return threadTask;
    }
    
    public Task DispatchAsync(Task threadTask, Action onComplete)
    {
        if (!_ready)
        {
            throw new InvalidOperationException("Dispatcher is not ready.");
        }

        lock (_lock)
        {
            _currentTasks.Add((threadTask, onComplete));
            TotalTasks++;
        }

        return threadTask;
    }

    /// <summary>
    /// Dispatches background work and schedules its completion callback without returning the created task.
    /// </summary>
    /// <param name="threadTask">The function to execute as the dispatched work.</param>
    /// <param name="onComplete">The callback to invoke with the result of the dispatched work when it completes on the main-thread.</param>
    /// <typeparam name="T">The type of result produced by the dispatched work.</typeparam>
    public void Dispatch<T>(Func<T> threadTask, Action<T> onComplete)
    {
        _ = DispatchAsync(threadTask, onComplete);
    }
    
    public void Dispatch<T>(Task<T> threadTask, Action<T> onComplete)
    {
        _ = DispatchAsync(threadTask, onComplete);
    }
    
    public void Dispatch(Task threadTask, Action onComplete)
    {
        _ = DispatchAsync(threadTask, onComplete);
    }

    public Task DispatchTaskAsync(Func<Task> threadTask, Action onComplete)
    {
        if (!_ready)
            throw new InvalidOperationException("Dispatcher is not ready.");

        return DispatchAsync(Task.Run(threadTask), onComplete);
    }

    public void DispatchTask(Func<Task> threadTask, Action onComplete)
    {
        _ = DispatchTaskAsync(threadTask, onComplete);
    }
    
    /// <summary>
    /// Queues the specified action to run on the main thread and completes when the action has been processed.
    /// </summary>
    /// <param name="task">The action to execute on the main thread.</param>
    /// <returns>A task that completes after the queued action has run.</returns>
    public async Task AddTaskToMainThread(Action task)
    {
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _mainTaskRunner.Enqueue(Tuple.Create(task, tcs));
        await tcs.Task;
    }

    public void Initialize()
    {
        
    }

    /// <summary>
    /// DO NOT call this method directly. Let the background service handle this.
    /// </summary>
    /// <param name="deltaTime">
    /// The elapsed time since the previous update.
    /// </param>
    public void PreUpdate(float deltaTime)
    {
        while (_mainTaskRunner.TryDequeue(out var task))
        {
            task.Item1();
            task.Item2.SetResult();
        }
        
        _ready = true;
        var total = 0;
        lock (_lock)
        {
            total = _currentTasks.Count;
        }
        for (var i = total - 1; i >= 0; i--)
        {
            (Task, Action) task;
            lock (_lock)
            {
                task = _currentTasks[i];
            }
            if (task.Item1.IsCompleted)
            {
                if (task.Item1.IsFaulted) 
                    _logger.LogError("Task failed: {0}", task.Item1.Exception);
                else
                {
                    try
                    {
                        task.Item2();
                        _logger.LogInformation("Task completed: {0}/{1}", TotalTasksCompleted, TotalTasks);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("Oncomplete task failed: {0}", ex);
                    }
                }

                lock (_lock)
                {
                    _currentTasks.RemoveAt(i);
                    TotalTasksCompleted++;
                }
            }
        }

        lock (_lock)
        {
            if (_currentTasks.Count == 0)
            {
                TotalTasksCompleted = 0;
                TotalTasks = 0;
            }
        }
    }

    /// <summary>
    /// DO NOT call this method directly. Let the background service handle this.
    /// </summary>
    /// <param name="deltaTime">The elapsed time, in seconds, since the previous update.</param>
    public void Update(float deltaTime)
    {
    }

    /// <summary>
    /// DO NOT call this method directly. Let the background service handle this.
    /// </summary>
    /// <param name="deltaTime">The elapsed time, in seconds, since the previous frame.</param>
    public void LateUpdate(float deltaTime)
    {
    }
}