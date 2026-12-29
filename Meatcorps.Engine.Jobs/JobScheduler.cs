using System.Collections.Concurrent;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Jobs.Data;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.Jobs;

public class JobScheduler : IDisposable
{
    public readonly JobSettings Settings;
    private readonly List<JobWorker> _workers = new();
    private readonly ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>[] _queue;
    private readonly SemaphoreSlim _completion = new(0, 1);
    private readonly ConcurrentQueue<Exception> _exceptions = new();
    private bool _disposed;
    private int _runningJobs;
    private int _runId;
    private int _highestQue;
    private bool _itemsScheduled;
    private int _queueId;
    private bool _waiting;
    private readonly ILogger<JobScheduler> _logger;
    public ThreadQueue<(Action<int, JobMetaData>, JobMetaData)> CurrentQueue { get; private set; }

    public int RunningJobs => _runningJobs;
    public bool IsRunning { get; private set; }

    public JobScheduler(JobSettings? settings = null)
    {
        _logger = LoggingService.GetLogger<JobScheduler>();
        Settings = settings ?? new JobSettings();
        _queue =
        [
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize),
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize),
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize),
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize),
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize),
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize),
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize),
            new ThreadQueue<(Action<int, JobMetaData>, JobMetaData)>(Settings.DefaultBatchSize)
        ];
    }
    
    public void ReportException(Exception ex) => _exceptions.Enqueue(ex);

    public void Initialize()
    {
        if (_workers.Count > 0)
            return;

        for (var i = 0; i < Settings.MaxThreads; i++)
            _workers.Add(new JobWorker(i, this));
        
        CurrentQueue = _queue[0];
    }

    public bool JobDone(JobHandle handle)
    {
        if (handle.RunId > _runId)
            return false;
        if (handle.RunId < _runId || (handle.RunId == _runId && !IsRunning))
            return true;
        
        return _queue[handle.Group][handle.Id].Item2.State == JobState.Completed;
    }

    public JobHandle Schedule(Action<int, JobMetaData> job, JobMetaData metaData = default)
    {
        metaData.State = JobState.Queued;
        _itemsScheduled = true;
        _highestQue = Math.Max(_highestQue, metaData.Group);
        var id = _queue[metaData.Group].Enqueue((job, metaData));
        
        if (IsRunning) {
            foreach (var worker in _workers)
            {
                if (worker.CurrentRunId != _runId)
                {
                    Interlocked.Increment(ref _runningJobs);
                    worker.Start(_runId);
                    break;
                }
            }

            return new JobHandle
            {
                Group = metaData.Group,
                Id = id,
                RunId = _runId
            };
        }
        
        return new JobHandle
        {
            Group = metaData.Group,
            Id = id,
            RunId = _runId + 1
        };
    }

    public void ScheduleForEach(Action<int, JobMetaData> job, int start, int end, int maxBatchSize = 0)
    {
        if (maxBatchSize == 0)
            maxBatchSize = Settings.DefaultBatchSize;

        for (var i = start; i < end; i += maxBatchSize)
        {
            var batchEnd = Math.Min(i + maxBatchSize, end);
            Schedule(job, new JobMetaData(i, batchEnd - i));
        }
    }

    public void Run()
    {
        if (_workers.Count == 0)
            Initialize();
        
        if (IsRunning)
            return;
        _waiting = true;   
        for (var queueId = 0; queueId <= _highestQue; queueId++)
        {
            var queue = _queue[queueId];
            CurrentQueue = queue;

            var workerCount = Math.Min(Settings.MaxThreads, queue.TotalInQueue);
            if (workerCount == 0)
                continue;

            var runId = Interlocked.Increment(ref _runId);
            _runningJobs = workerCount;
            IsRunning = true;

            for (var i = 0; i < workerCount; i++)
                _workers[i].Start(runId);


            _completion.Wait();
            IsRunning = false;
            
            queue.Reset();
        }

        _highestQue = 0;
        _queueId = 0;
        _itemsScheduled = false;
        _waiting = false;
        while (_exceptions.TryDequeue(out var ex))
        {
            throw ex;
        }
    }

    public bool RunNonBlocking()
    {
        if (!_itemsScheduled)
            return true;
        
        CurrentQueue = _queue[_queueId];
        
        if (CurrentQueue.TotalInQueue > 0 && !IsRunning)
        {
            var workerCount = Math.Min(_workers.Count, CurrentQueue.TotalInQueue);
            var runId = Interlocked.Increment(ref _runId);
            _runningJobs = workerCount;    
            IsRunning = true;
            
            for (var i = 0; i < workerCount; i++)
                _workers[i].Start(runId);
        }
        
        while (_exceptions.TryDequeue(out var ex))
        {
            throw ex;
        }
        
        if (_runningJobs > 0)
            return false;

        CurrentQueue.Reset();
        
        if (_queueId < _highestQue)
        {
            _queueId++;
            CurrentQueue = _queue[_queueId];
            IsRunning = false;
            return false;
        }
        
        _queueId = 0;
        IsRunning = false;
        _highestQue = 0;
        _itemsScheduled = false;
        return true;
    }

    public void DebugWorkers()
    {
        foreach (var worker in _workers)
        {
            _logger.LogDebug("{WorkerId}:{Stop} ({WorkerCurrentJobId})", worker.Id, worker.CurrentRunId == -1 ? "STOP" : "RUN ", worker.CurrentJobId);
        }
    }

    public void RunnerFinished(int runId)
    {
        if (runId != _runId)
            return;

        var remaining = Interlocked.Decrement(ref _runningJobs);
        if (remaining == 0 && IsRunning && _waiting)
        {
            _completion.Release();
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        foreach (var worker in _workers)
            worker.Dispose();

        foreach (var queue in _queue)
            queue.Dispose();
        
        _completion.Dispose();
    }
}