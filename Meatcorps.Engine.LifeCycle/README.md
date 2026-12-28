# Meatcorps.Engine.LifeCycle

`Meatcorps.Engine.LifeCycle` provides the lifecycle infrastructure for engine hosts: named stages with prioritized callbacks, profiles, primary task supervision, host configuration, and frame timing. A concrete host supplies the actual application loop; for example, `Meatcorps.Engine.RayLib` provides `RaylibLifeCycleHost`.

## Install

```sh
dotnet add package Meatcorps.Engine.LifeCycle --prerelease
```

The repository's shared build configuration targets .NET 8 and .NET 10. The project references `Meatcorps.Engine.Core` and `Meatcorps.Engine.Jobs`.

## Register stage callbacks

Register callbacks on a concrete `HostLifeCycleBase` after creating it. The host chooses when to execute each stage and the delta time passed to callbacks.

```csharp
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;

// host is an existing HostLifeCycleBase implementation.
LifeCycleStageHandle update = host.Register(
    DefaultLifeCycleStages.Update,
    deltaTime => Console.WriteLine($"Frame: {deltaTime} seconds"),
    priority: 50,
    profile: "default",
    enabled: true);

// Temporarily disable and later re-enable the callback.
update.SetEnabled(false);
update.SetEnabled(true);

// Unregister when no longer needed.
update.Dispose();
```

The default profile is `default`; set `host.Profile` to select another. A callback runs only when enabled and its profile matches the host profile, or its profile is `*`. Stage collections execute lower priorities first with `ExecuteForward` and higher priorities first with `ExecuteBackward`. Additions and removals are applied when the stage next executes. Registering an unknown stage throws an `ArgumentException`; derived hosts can provide additional stage names through `AdditionalStageNames`.

The default stages are `PreInitialization`, `PostInitialization`, `BeforeUpdate`, `PreUpdate`, `Update`, `LateUpdate`, `FixedUpdate`, `AfterUpdate`, `PreRender`, `Render`, `PostRender`, `PreClosing`, and `AfterClosing`. Their execution order and direction depend on the concrete host. For example, the Raylib host runs fixed updates before its variable update stages and runs `LateUpdate` and `PostRender` backwards.

## Primary tasks and background services

`PrimaryLifeCycleTask` registers itself in the global primary-task list. Its implementation supplies `Start`, `Stop`, and a `Task` representing its lifetime; `SyncFrame` can perform work each iteration. A host is also a primary task. Create a `PrimaryLifeCycleTaskWatcher` and call `Run()` to supervise registered tasks. `Run()` executes its loop synchronously until no primary tasks remain, then disposes the global object manager and returns a completed task.

The watcher starts new tasks in ascending priority order, calls `SyncFrame` on incomplete tasks, and removes completed tasks unless `AutoRestart` is enabled. Faulted tasks are logged. It initializes registered `IBackgroundService` instances and calls their `PreUpdate`, `Update`, and `LateUpdate` methods each iteration. `Shutdown()` calls `Stop()` on the primary tasks; each implementation is responsible for completing its own task. `UnregisterBackgroundService` queues a service for removal and disposes it if it implements `IDisposable`.

`DispatcherHostLifeCycleMonitor` is an optional primary task for dispatcher-driven loading. On the host's `PostInitialization` stage it switches to its configured loading profile, marks the dispatcher ready, and invokes registered `IAfterInitialize.LoadDispatch` callbacks. It restores the previous profile when the dispatcher has no tasks. Set `TakeOverByLoad` to request a loading-profile switch for later dispatcher work. The monitor requires a registered `Dispatcher`, host, and `IAfterInitialize` list.

## Host configuration

`HostConfig` supplies defaults for window dimensions (1920 × 1080), fullscreen, monitor, borderless positioning, VSync, and frame rate (60). `HostConfigFromFile` wraps an `IHostConfig` and reads and writes the `Graphics` group of the globally registered `IUniversalConfig`, falling back to the supplied defaults for missing values. How settings are applied and persisted depends on the concrete host and configuration implementation.

## Frame timing

`TimeService` accepts an `ITimeProvider`. A host can call `UpdateFrameTimes()` once per frame, drain fixed steps with `TryDequeueStep(out var fixedDeltaTime)`, and then call `FinalizeFrame()` to calculate interpolation `Alpha`. `DeltaTime` is scaled by `DeltaMultiplier`; `TotalTime` is elapsed provider time. Frame deltas above 0.25 seconds are clamped before scaling.

The default fixed update rate is 60 Hz and the default catch-up limit is four steps per frame. When another step is pending after the limit is reached, the remaining accumulator is dropped and `HitCatchUpCapThisFrame` is set. `StepsThisFrame` reports the number of fixed steps dequeued.

## License

MIT. See [LICENSE](LICENSE).
