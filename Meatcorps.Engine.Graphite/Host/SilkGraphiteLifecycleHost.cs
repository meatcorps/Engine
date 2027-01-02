using System.Diagnostics;
using Meatcorps.Engine.Core.Interfaces.Time;
using Meatcorps.Engine.Core.Utilities;
using Meatcorps.Engine.Graphite.Config;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Config;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.LifeCycle.Tools;
using Prowl.Graphite;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using Monitor = Silk.NET.Windowing.Monitor;

namespace Meatcorps.Engine.Graphite.Host;

public class SilkGraphiteLifecycleHost: HostLifeCycleBase, IDisposable
{
    private readonly IHostConfig _config;
    public const string OnResize = "OnResize";
    private IWindow _window;
    private IInputContext _inputContext;
    private TimeService _timeService;
    private TaskCompletionSource _runSource;
    private long _frameStart;
    private readonly GraphiteConfig _graphiteConfig;
    private GraphicsDevice _device;

    public SilkGraphiteLifecycleHost(GraphiteConfig graphiteConfig, IHostConfig config, string name = "default") : base(config, name)
    {
        _config = config;
        _graphiteConfig = graphiteConfig;
    }

    public override IEnumerable<string> AdditionalStageNames => [OnResize];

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
        
        
        // Todo: react and set based on config fullscreen and more
        _window = Window.Create(
            WindowOptions.Default with
            {
                Size = new Vector2D<int>(Config.WindowWidth, Config.WindowHeight),
                ShouldSwapAutomatically = false,
                VSync = Config.VSync,
                API = _graphiteConfig.Api,
                WindowState = _config.Fullscreen ? WindowState.Fullscreen : WindowState.Normal,
                VideoMode = VideoMode.Default,
            });

        _window.Load += () =>
        {
            _device = CreateDevice();
            _inputContext = _window.CreateInput();
            ServiceContainer.Register(_device);
            ServiceContainer.Register(_window);
            ServiceContainer.Register(_inputContext);
            Stages[DefaultLifeCycleStages.PostInitialization].ExecuteForward(0);
            Stages[DefaultLifeCycleStages.PostInitialization].AutoRunOnRegister = true;
        };

        _window.FramebufferResize += s =>
        {
            _device.ResizeMainWindow((uint)s.X, (uint)s.Y);
            Stages[OnResize].ExecuteForward(0);
        };
        
        _window.Closing += () =>
        {
            Stages[DefaultLifeCycleStages.PreClosing].ExecuteForward(0);
            Stages[DefaultLifeCycleStages.AfterClosing].ExecuteForward(0);
            _runSource.TrySetResult();
        };
        
        _window.Initialize();
        
        SetVideoConfig();
    }

    private void SetVideoConfig()
    {
        var monitor = Monitor.GetMonitors(_window).ToArray();
        
        _window.WindowBorder = _graphiteConfig.AllowResize ? WindowBorder.Resizable : WindowBorder.Fixed;
        
        if (_config.Fullscreen)
        {
            _window.WindowState = WindowState.Fullscreen;
            if (_config.MonitorIndex >= 0 && _config.MonitorIndex < monitor.Length)
                _window.Monitor = monitor[_config.MonitorIndex];
        }

        if (_config.Borderless)
        {
            _window.WindowState = WindowState.Maximized;
            _window.WindowBorder = WindowBorder.Hidden;
        }

        if (_config is { Fullscreen: false, Borderless: false })
        {
            _window.WindowState = WindowState.Normal;
        }

        if (_config.Fullscreen)
        {
            foreach (var mode in _window.Monitor!.GetAllVideoModes())
            {
                if (!mode.Resolution.HasValue || _config.WindowWidth != mode.Resolution.Value.X || _config.WindowHeight != mode.Resolution.Value.Y) 
                    continue;
                _window.Size = mode.Resolution!.Value;
                break;
            }
        }
        else if (_config is { Fullscreen: false, Borderless: false })
        {
            _window.Size = new Vector2D<int>(_config.WindowWidth, _config.WindowHeight);
        }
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
        
        while (_timeService.TryDequeueStep(out var fixedDeltaTime))
        {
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
        
        base.SyncFrame();
    }
    
    private GraphicsDevice CreateDevice()
    {
        switch (_graphiteConfig.Backend)
        {
            case GraphicsBackend.Vulkan:
                if (_window.API.API != ContextAPI.Vulkan)
                    throw new Exception("Attempted to make a Vulkan graphics device without an available Vulkan API");
                
                _graphiteConfig.Swapchain.Width = (uint)_window.FramebufferSize.X;
                _graphiteConfig.Swapchain.Height = (uint)_window.FramebufferSize.Y;
                _graphiteConfig.Swapchain.Source = SwapchainSource.CreateVulkan(_window.VkSurface!);

                return GraphicsDevice.CreateVulkan(_graphiteConfig.Options, _graphiteConfig.Swapchain, _graphiteConfig.VulkanOptions);
            default:
                throw new Exception($"Unsupported graphics backend: {_graphiteConfig.Backend}");
        }
    }

    public override void ConfigChanged(string group, string key, object value)
    {
        SetVideoConfig();
    }

    public override void Stop()
    {
        _window.Close();
        base.Stop();
    }

    public void Dispose()
    {
        _device.Dispose();
        _inputContext.Dispose();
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