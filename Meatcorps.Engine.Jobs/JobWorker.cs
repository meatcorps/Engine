using Meatcorps.Engine.Jobs.Data;

namespace Meatcorps.Engine.Jobs;

public class JobWorker : IDisposable
{
    private readonly CancellationTokenSource _cts;
    private readonly JobScheduler _scheduler;
    private readonly Task _task;
    private readonly AutoResetEvent _wakeEvent = new(false);
    private int _isScheduled;
    public int CurrentRunId { get; private set; }

    public readonly int Id;
    public int CurrentJobId { get; private set; }

    public JobWorker(int id, JobScheduler scheduler)
    {
        _cts = new CancellationTokenSource();
        Id = id;
        _scheduler = scheduler;
        _task = Task.Run(BackgroundRunner);
    }

    public void Start(int runId)
    {
        CurrentRunId = runId;

        // Only schedule/wake this worker if it was not already active.
        if (Interlocked.Exchange(ref _isScheduled, 1) == 0)
            _wakeEvent.Set();
    }

    private Task BackgroundRunner()
    {
        while (!_cts.IsCancellationRequested)
        {
            _wakeEvent.WaitOne();

            if (_cts.IsCancellationRequested)
                return Task.CompletedTask;

            var runId = CurrentRunId;
            try
            {
                while (true)
                {
                    ref var job = ref _scheduler.CurrentQueue.Dequeue(out var success);
                    CurrentJobId = job.Item2.Id;
                    job.Item2.Worker = Id;
                    job.Item2.State = JobState.Running;
                    if (!success)
                        break;
                    job.Item1(Id, job.Item2);
                    job.Item2.State = JobState.Completed;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(
                    "#################################### JOB ERROR!!! ###############################################");
                Console.WriteLine(e);
                Console.WriteLine(
                    "####################################################################################################");
                
            }
            finally
            {
                Interlocked.Exchange(ref _isScheduled, 0);
                _scheduler.RunnerFinished(runId);
                CurrentRunId = -1;
            }
        }
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _cts.Cancel();
        _wakeEvent.Set(); // wake thread so it can exit
        _task.Wait();

        _wakeEvent.Dispose();
        _cts.Dispose();
    }
}