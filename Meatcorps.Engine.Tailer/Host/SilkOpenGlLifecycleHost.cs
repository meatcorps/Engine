using System.Diagnostics;
using Meatcorps.Engine.Core.Interfaces.Time;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Utilities;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Config;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.LifeCycle.Tools;
using Silk.NET.Core;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using StbImageSharp;

namespace Meatcorps.Engine.Tailer.Host;

public class SilkOpenGlLifecycleHost: HostLifeCycleBase, IDisposable
{
    private IWindow _window;
    private GL _gl;
    private IInputContext _inputContext;
    private TimeService _timeService;
    private TaskCompletionSource _runSource;
    private long _frameStart;

    public SilkOpenGlLifecycleHost(IHostConfig config, string name = "default") : base(config, name)
    {
    }

    public override void Start()
    {
        base.Start();
        _runSource = new TaskCompletionSource();
        Task = _runSource.Task;
        _timeService = new TimeService(new InternalTimeProvider());
        
        UpdateLoopTime = new FrameTimer();
        RenderLoopTime = new FrameTimer();
        Stages[DefaultLifeCycleStages.PreInitialization].ExecuteForward(0);
        Stages[DefaultLifeCycleStages.PreInitialization].AutoRunOnRegister = true;
        
        _window = Window.Create(
            WindowOptions.Default with
            {
                Size = new Vector2D<int>(Config.WindowWidth, Config.WindowHeight),
                ShouldSwapAutomatically = false,
                VSync = Config.VSync,
                IsEventDriven = true
            });

        _window.Load += () =>
        {
            _gl = _window.CreateOpenGL();
            _inputContext = _window.CreateInput();
            ServiceContainer.Register(_gl);
            ServiceContainer.Register(_window);
            ServiceContainer.Register(_inputContext);
            Stages[DefaultLifeCycleStages.PostInitialization].ExecuteForward(0);
            Stages[DefaultLifeCycleStages.PostInitialization].AutoRunOnRegister = true;
        };

        _window.FramebufferResize += s =>
        {
            _gl.Viewport(s);
        };
        
        _window.Closing += () =>
        {
            Stages[DefaultLifeCycleStages.PreClosing].ExecuteForward(0);
            Stages[DefaultLifeCycleStages.AfterClosing].ExecuteForward(0);
            _runSource.TrySetResult();
        };
        
        _window.Initialize();
    }

    public FrameTimer RenderLoopTime { get; private set; }

    public FrameTimer UpdateLoopTime { get; private set; }

    public override void SyncFrame()
    {
        if (_window.IsClosing)
            return;
        
        _frameStart = Stopwatch.GetTimestamp();
        
        Stages[DefaultLifeCycleStages.BeforeUpdate].ExecuteForward(0);
        _timeService.UpdateFrameTimes();
        
        _window.DoEvents();
        _window.DoUpdate();
        
        var totalSteps = 0;
        while (_timeService.TryDequeueStep(out var fixedDeltaTime))
        {
            totalSteps++;
            Stages[DefaultLifeCycleStages.FixedUpdate].ExecuteForward(fixedDeltaTime);
        }
        
        _timeService.FinalizeFrame();

        using (UpdateLoopTime.Scope())
        {
            Stages[DefaultLifeCycleStages.PreUpdate].ExecuteForward(_timeService.DeltaTime);
            Stages[DefaultLifeCycleStages.Update].ExecuteForward(_timeService.DeltaTime);
            Stages[DefaultLifeCycleStages.LateUpdate].ExecuteBackward(_timeService.DeltaTime);
        }
        
        Stages[DefaultLifeCycleStages.AfterUpdate].ExecuteForward(_timeService.DeltaTime);
        
        _window.DoRender();
        Stages[DefaultLifeCycleStages.PreRender].ExecuteForward(_timeService.DeltaTime);
        
        using (RenderLoopTime.Scope())
        {
            Stages[DefaultLifeCycleStages.Render].ExecuteForward(_timeService.DeltaTime);
        }
        
        Stages[DefaultLifeCycleStages.PostRender].ExecuteBackward(_timeService.DeltaTime);

        _window.GLContext!.SwapBuffers();
        
        // Todo: Make this centralized
        if (Config.FrameRate > 0)
        {
            var target = TimeSpan.FromSeconds(1.0 / Config.FrameRate);
            var elapsed = Stopwatch.GetElapsedTime(_frameStart);
            var remaining = target - elapsed;

            _window.Title = $"Meatcorps Engine Tailer - {totalSteps} steps | Time left: {remaining.TotalMilliseconds}ms";
            if (remaining > TimeSpan.Zero)
                Thread.Sleep(remaining);
        }
        
        base.SyncFrame();
    }

    public override void Stop()
    {
        _window.Close();
        base.Stop();
    }

    public void Dispose()
    {
        _window?.Dispose();
    }
}

public class InternalTimeProvider: ITimeProvider
{
    public double NowInSeconds()
    {
        return Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
    }
}