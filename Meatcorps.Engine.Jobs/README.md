# Meatcorps.Engine.Jobs

`Meatcorps.Engine.Jobs` provides two tools for game applications:

- `JobScheduler` runs queued work in parallel on a pool of worker threads.
- `GameTaskRunner` runs cooperative async methods on the game thread, resuming them on later frames.

The scheduler is useful for CPU-bound work that can safely run away from the main thread. The game-task runner is useful for coordinating frame-based gameplay and asynchronous I/O without blocking the game loop.

## Install

Add the NuGet package to a .NET project:

```sh
dotnet add package Meatcorps.Engine.Jobs
```

The package targets .NET 8 and .NET 10 and depends on `Meatcorps.Engine.Core`.

## Parallel jobs

Create a scheduler, enqueue jobs, and call `Run()` to execute the pending work. `Run()` initializes the worker threads automatically and blocks until all queued groups have completed.

```csharp
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.Jobs.Data;

using var scheduler = new JobScheduler();

JobHandle handle = scheduler.Schedule(
    (workerId, metadata) =>
    {
        Console.WriteLine($"Job {metadata.Id} ran on worker {workerId}");
    },
    new JobMetaData(id: 1));

scheduler.Run();

if (scheduler.JobDone(handle))
    Console.WriteLine("Job finished");
```

Each callback receives the worker's ID and a `JobMetaData` value. Metadata includes an `Id`, a `Start` and `Length` range for batched work, a `Group`, the executing `Worker`, and a `State` (`Queued`, `Running`, or `Completed`).

### Batch a range

`ScheduleForEach` divides a half-open range `[start, end)` into batches. Each callback receives the batch start and length; a zero or omitted batch size uses `JobSettings.DefaultBatchSize` (100 by default).

```csharp
var values = new int[10_000];

using var scheduler = new JobScheduler();
scheduler.ScheduleForEach((workerId, batch) =>
{
    var end = batch.Start + batch.Length;
    for (var i = batch.Start; i < end; i++)
        values[i] = i * i;
}, start: 0, end: values.Length);

scheduler.Run();
```

Jobs execute concurrently. Keep shared state synchronized, assign independent ranges to each batch where possible, and do not call APIs that require the game or UI thread from a job callback.

### Queue groups

Set `JobMetaData.Group` to put work in an ordered queue. The scheduler processes group `0` before group `1`, and so on; there are eight queues, so valid group values are `0` through `7`. For example:

```csharp
using var scheduler = new JobScheduler();

scheduler.Schedule((workerId, metadata) => Console.WriteLine("Prepare assets"),
    new JobMetaData(id: 10) { Group = 0 });
scheduler.Schedule((workerId, metadata) => Console.WriteLine("Load level"),
    new JobMetaData(id: 11) { Group = 1 });
scheduler.Run();
```

The next group starts after the previous group has finished. Jobs within a group run in parallel, so group ordering does not imply ordering between jobs in the same group.

### Pump without blocking

Use `RunNonBlocking()` from an update loop to start work and poll for completion. Unlike `Run()`, it does not initialize workers: call `Initialize()` first. Continue calling it until it returns `true`.

```csharp
var scheduler = new JobScheduler();
scheduler.Initialize();
scheduler.Schedule((workerId, metadata) => Console.WriteLine("Background work"));

// In the application's update loop:
if (scheduler.RunNonBlocking())
{
    // All scheduled queue groups have completed.
    scheduler.Dispose();
}
```

Dispose the scheduler when it is no longer needed. Job callbacks run on worker threads; exceptions thrown from a callback are written to the console by the worker and are not automatically rethrown by `Run()`.

## Frame-driven async tasks

`GameTask` is a custom awaitable for cooperative methods that should resume through the game loop. `GameTaskRunner.Instance` is a singleton. Its public methods are not thread-safe and should be called only on the thread that created the runner.

Use `GameTaskBackgroundService.Load()` during startup to register a Core background service. Its `Update()` calls `GameTaskRunner.Instance.RunNextFrame()`, so the host must update registered background services once per frame.

```csharp
using System;
using System.Threading.Tasks;
using Meatcorps.Engine.Jobs.Async;

GameTaskBackgroundService.Load(); // During application startup

public sealed class IntroSequence : AsyncGameObjectBase
{
    public async GameTask PlayAsync()
    {
        Console.WriteLine("Show title");
        await Next();          // Resume on the next game frame
        await Delay(60);       // Wait 60 frames

        await RunTask(() => Task.Delay(100)); // Replace with asynchronous I/O

        Console.WriteLine("Continue on the game thread");
    }
}
```

`Next()` is equivalent to `Delay(1)`. `Delay(frameCount)` requires a positive frame count. `RunTask(Func<Task>)` runs the external operation on the thread pool and resumes the awaiting `GameTask` on a subsequent frame when that operation completes.

You can also start a `GameTask` directly through the runner: `StartImmediately` invokes it immediately, while `StartYielded` schedules it to begin on the next frame. The runner must continue to be pumped with `RunNextFrame()` for yielded continuations to run.

### Cancellation and errors

Exceptions in a `GameTask` are stored on the task and rethrown when it is awaited. `GameTaskBackgroundService.Dispose()` calls `CancelAllTasks()` to stop active game tasks. Cancellation is delivered to those tasks as an exception; it does not cancel external `Task` operations started with `RunTask`. Cancel or complete those operations yourself before shutting down. An external operation that faults or is cancelled before normal completion does not trigger its waiting `GameTask`, so handle failures inside the external operation and ensure it completes successfully when the runner should resume.

## Configuration

`JobScheduler` accepts an optional `JobSettings` instance:

```csharp
var scheduler = new JobScheduler(new JobSettings
{
    MaxThreads = 4,
    DefaultBatchSize = 64
});
```

`MaxThreads` defaults to `Environment.ProcessorCount`; `DefaultBatchSize` defaults to `100`. `InitialBufferSize` is also exposed by `JobSettings` (default `1000`), but is not currently used to size the scheduler's queues.

## License

MIT. See [LICENSE](LICENSE) for details.
