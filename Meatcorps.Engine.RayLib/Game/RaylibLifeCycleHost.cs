using System.Numerics;
using Meatcorps.Engine.Core.Interfaces.Time;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Settings;
using Meatcorps.Engine.Core.Utilities;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Config;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.LifeCycle.Tools;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Game;

public class RaylibLifeCycleHost: HostLifeCycleBase
{
    private TimeService _timeService;
    public KeyboardKey ExitKey { get; set; }
    private TaskCompletionSource _runSource;
    public string Title { get; set; }

    public RaylibLifeCycleHost(string title, KeyboardKey exitKey, IHostConfig config, string name = "default") : base(config, name)
    {
        ExitKey = exitKey;
        Title = title;
    }

    public override void Start()
    {
        base.Start();
        _timeService = (TimeService)GlobalObjectManager.ObjectManager.Get<ITimeService>()!;
        
        UpdateLoopTime = new FrameTimer();
        RenderLoopTime = new FrameTimer();
        
        Stages[DefaultLifeCycleStages.PreInitialization].ExecuteForward(0);
        
        Raylib.InitWindow(Config.WindowWidth, Config.WindowHeight, Title);
        Raylib.SetExitKey(ExitKey);
        Raylib.SetTargetFPS(Config.FrameRate);
        
        if (Config.Borderless)
            SetBorderlessWindow();
        
        if (Config.Fullscreen)
            SetFullscreen();
        
        Stages[DefaultLifeCycleStages.PostInitialization].ExecuteForward(0);

        AutoRestart = false;
        _runSource = new TaskCompletionSource();
        Task = _runSource.Task;
    }

    public FrameTimer RenderLoopTime { get; private set; }

    public FrameTimer UpdateLoopTime { get; private set; }

    public void SetFps(int? fps)
    {
        if (fps is not null)
            Config.FrameRate = fps.Value;
        
        Raylib.SetTargetFPS(Config.FrameRate);
    }


    public void SetMultiplier(float multiplier)
    {
        _timeService.DeltaMultiplier = multiplier;
    }

    public void SetFullscreen(bool fullscreen = true)
    {
        if (Raylib.IsWindowFullscreen() == fullscreen)
            return;

        Config.Borderless = false;

        var monitor = Config.MonitorIndex;
        if (monitor > -1)
            Raylib.SetWindowMonitor(monitor);
        Raylib.ToggleFullscreen();
        Config.WindowWidth = Raylib.GetScreenWidth();
        Config.WindowHeight = Raylib.GetScreenHeight();
    }

    public void SetBorderlessWindow(bool borderless = true)
    {
        if (borderless == Config.Borderless)
            return;

        Config.Borderless = !borderless;

        if (Config.BorderlessX != -1 && Config.BorderlessY != -1)
            Raylib.SetWindowPosition(Config.BorderlessX, Config.BorderlessY);


        Raylib.ToggleBorderlessWindowed();
    }

    public void SetWindowSize(int newWidth, int newHeight)
    {
        Config.WindowWidth = newWidth;
        Config.WindowHeight = newHeight;
        Raylib.SetWindowSize(newWidth, newHeight);
    }

    public Vector2 GetWindowSize()
    {
        return new Vector2(Raylib.GetScreenWidth(), Raylib.GetScreenHeight());
    }

    public void SetExistKey(KeyboardKey key = KeyboardKey.Null)
    {
        ExitKey = key;
    }

    public override void SyncFrame()
    {
        if (Raylib.WindowShouldClose())
        {
            Stages[DefaultLifeCycleStages.PreClosing].ExecuteForward(0);
            Raylib.CloseWindow();
            Stages[DefaultLifeCycleStages.AfterClosing].ExecuteForward(0);
            
            _runSource.TrySetResult();
            GlobalObjectManager.ObjectManager.Get<PrimaryLifeCycleTaskWatcher>()!.Shutdown();
            return;
        }
        
        Stages[DefaultLifeCycleStages.BeforeUpdate].ExecuteForward(0);
        _timeService.UpdateFrameTimes();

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
        
        Stages[DefaultLifeCycleStages.PreRender].ExecuteForward(_timeService.DeltaTime);
        
        using (RenderLoopTime.Scope())
        {
            Stages[DefaultLifeCycleStages.Render].ExecuteForward(_timeService.DeltaTime);
        }
        
        Stages[DefaultLifeCycleStages.PostRender].ExecuteBackward(_timeService.DeltaTime);

        if (MeatcorpsEngineLibSettings.IsDebug) 
            Raylib.SetWindowTitle(
                $"Steps: {totalSteps}, Update time {UpdateLoopTime}, Render time {RenderLoopTime}, FPS {Raylib.GetFPS()}");
        
        base.SyncFrame();
    }

    public override void ConfigChanged(string group, string key, object value)
    {
        var width = Config.WindowWidth;
         
        var height = Config.WindowHeight;
        
        SetWindowSize(width, height);
        SetBorderlessWindow(Config.Borderless);
        SetFullscreen(Config.Fullscreen);
        SetFps(Config.FrameRate);

        base.ConfigChanged(group, key, value);
    }
}