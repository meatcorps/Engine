using Meatcorps.Engine.Core.Data;
using Meatcorps.Engine.Core.Interfaces.Config;
using Meatcorps.Engine.Core.Interfaces.Resource;
using Meatcorps.Engine.Core.Interfaces.Time;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Settings;
using Meatcorps.Engine.Core.Storage.Services;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Config;
using Meatcorps.Engine.LifeCycle.Interfaces;
using Meatcorps.Engine.LifeCycle.Services;
using Meatcorps.Engine.LifeCycle.Tools;
using Meatcorps.Engine.RayLib.Abstractions;
using Meatcorps.Engine.RayLib.Audio;
using Meatcorps.Engine.RayLib.Camera;
using Meatcorps.Engine.RayLib.Game;
using Meatcorps.Engine.RayLib.Input;
using Meatcorps.Engine.RayLib.Interfaces;
using Meatcorps.Engine.RayLib.PostProcessing.Abstractions;
using Meatcorps.Engine.RayLib.Providers;
using Meatcorps.Engine.RayLib.Renderer;
using Meatcorps.Engine.RayLib.Resources;
using Meatcorps.Engine.RayLib.Scenes;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Modules;

public class RayLibModule
{
    private readonly IUniversalConfig _config;
    private ICamera? _camera;
    private KeyboardKey _exitKey = KeyboardKey.Escape;
    private HostConfig _hostConfig = new HostConfig();
    private string _title = "Meatcorps Engine";
    private List<(string, IRenderTargetStrategyRenderer)> _debugRenderTargets = new List<(string, IRenderTargetStrategyRenderer)>();
    private bool _useRaylibLog = true;
    
    public RayLibModule()
    {
        GlobalObjectManager.ObjectManager.Register(new Dispatcher());
        _config = GlobalObjectManager.ObjectManager.Get<IUniversalConfig>() ?? new FallbackConfig();
        GlobalObjectManager.ObjectManager.Register<ITimeService>(new TimeService(new RaylibTimeProvider()));
        var host = new RaylibLifeCycleHost(_title, _exitKey, new HostConfigFromFile(_hostConfig));
        GlobalObjectManager.ObjectManager.Register(new DispatcherHostLifeCycleMonitor("loading"));
        GlobalObjectManager.ObjectManager.Register(new PrimaryLifeCycleTaskWatcher());
        GlobalObjectManager.ObjectManager.Register(host);
        GlobalObjectManager.ObjectManager.Register<HostLifeCycleBase>(host);
        GlobalObjectManager.ObjectManager.RegisterList<IAfterInitialize>();
        GlobalObjectManager.ObjectManager.RegisterList<IPostProcessor>();
        GlobalObjectManager.ObjectManager.RegisterList<IRenderTargetStrategyRenderer>();
        var raylibResource = GlobalObjectManager.ObjectManager.Get<IRaylibResource>();

        if (raylibResource is null || MeatcorpsEngineLibSettings.IsDebug)
            raylibResource = new FileResourceLoader();

        GlobalObjectManager.ObjectManager.Register(raylibResource);
        GlobalObjectManager.ObjectManager.Register<IResource>(raylibResource);
    }

    public static RayLibModule Setup()
    {
        return new RayLibModule();
    }
    
    public RayLibModule UseRaylibLog(bool useRaylibLog)
    {
        _useRaylibLog = useRaylibLog;
        return this;
    }

    public RayLibModule SetInitialSize(int width, int height)
    {
        _hostConfig.WindowWidth = _config.GetOrDefault("Graphics", "WindowWidth", width, false);
        _hostConfig.WindowHeight = _config.GetOrDefault("Graphics", "WindowHeight", height, false);
        return this;
    }

    public RayLibModule AutoSize()
    {
        
        _hostConfig.WindowWidth = _config.GetOrDefault("Graphics", "WindowWidth", 0, false);
        _hostConfig.WindowHeight = _config.GetOrDefault("Graphics", "WindowHeight", 0, false);
        if (_hostConfig.WindowWidth == 0 || _hostConfig.WindowHeight == 0)
        {
            _hostConfig.WindowWidth = Raylib.GetScreenWidth();
            _hostConfig.WindowHeight = Raylib.GetScreenHeight();
        }
        
        return this;
    }

    public RayLibModule StartInFullscreen()
    {
        _config.GetOrDefault("Graphics", "FullScreen", true, false);
        return this;
    }

    public RayLibModule SetTitle(string title)
    {
        _title = title;
        return this;
    }

    public RayLibModule SetFps(int fps)
    {
        _hostConfig.FrameRate = fps;
        return this;
    }

    public RayLibModule SetCustomCamera(ICamera camera)
    {
        _camera = camera;
        return this;
    }

    public RayLibModule SetFixedSizeCamera(int targetWidth, int targetHeight, bool pixelPerfect = true)
    {
        if (MeatcorpsEngineLibSettings.IsDebug)
        {
            if (!_config.GetOrDefault("Debug", "SetFixedSizeCamera", true))
                return this;

            targetWidth = _config.GetOrDefault("Debug", "SetFixedSizeCamera_TargetWidth", targetWidth);
            targetHeight = _config.GetOrDefault("Debug", "SetFixedSizeCamera_TargetHeight", targetHeight);
        }

        _camera = new FixedSizeCamera(targetWidth, targetHeight);

        var renderTargetStrategy = new PixelPerfectRenderTarget(targetWidth, targetHeight).SetFullScreen();
        renderTargetStrategy.Bounds = new RectF(0, 0, 1, 1);
        renderTargetStrategy.UsePercentage = true;
        renderTargetStrategy.Camera = _camera;
        RegisterRenderTargetStrategy(renderTargetStrategy);
        RegisterRenderTargetStrategy(
            new PixelPerfectRenderTarget(renderTargetStrategy.RenderWidth, renderTargetStrategy.RenderHeight)
                .SetFullScreen(), "UI");

        return this;
    }

    public RayLibModule SetResource<T>(T instance, string tag = "default") where T : class, IAfterInitialize
    {
        if (MeatcorpsEngineLibSettings.IsDebug)
        {
            if (!_config.GetOrDefault("Debug", "SetResource_" + instance.GetType().Name, true))
                return this;
        }

        GlobalObjectManager.ObjectManager.Add<IAfterInitialize>(instance);
        GlobalObjectManager.ObjectManager.Register(instance, tag);
        return this;
    }

    public RayLibModule SetProcessing<T>(T postProcessor) where T : class, IPostProcessor
    {
        if (MeatcorpsEngineLibSettings.IsDebug)
        {
            if (!_config.GetOrDefault("Debug", "SetProcessing_" + postProcessor.GetType().Name, true))
                return this;
        }

        GlobalObjectManager.ObjectManager.Add<IPostProcessor>(postProcessor);
        GlobalObjectManager.ObjectManager.Add<IAfterInitialize>(postProcessor);
        
        if (postProcessor is IConfigChangeTracker tracker)
            GlobalObjectManager.ObjectManager.Add(tracker);
        
        GlobalObjectManager.ObjectManager.Register(postProcessor);
        return this;
    }

    public RayLibModule SetExitKey(KeyboardKey key = KeyboardKey.Null)
    {
        _exitKey = key;
        return this;
    }

    public RayLibModule Load<T>(T scene) where T : BaseScene
    {
        GlobalObjectManager.ObjectManager.Register(new AudioDriver());
        GlobalObjectManager.ObjectManager.Register(new RaylibMouseDevice());
        var sceneManager = GlobalObjectManager.ObjectManager.Register(new RaylibSceneManager());
        sceneManager.SwitchScene(new DefaultAssetLoaderScene("loading"), "loading");
        if (_camera is null)
            _camera = new FallBackCamera();
        
        if (!GlobalObjectManager.ObjectManager.GetList<IRenderTargetStrategyRenderer>()!.Any())
        {
            RegisterRenderTargetStrategy(new BasicScreenRenderTarget().SetFullScreen());
            RegisterRenderTargetStrategy(new BasicScreenRenderTarget().SetFullScreen(), "UI");
        }

        FinalRenderer();

        var host = GlobalObjectManager.ObjectManager.Get<RaylibLifeCycleHost>()!;
        host.ExitKey = _exitKey;
        host.Title = _title;
        sceneManager.SwitchScene(scene);

        return this;
    }

    private void FinalRenderer()
    {
        var finalRenderer = new BasicScreenRenderTarget().SetFullScreen();
        var mainRenderer = GlobalObjectManager.ObjectManager.Get<IRenderTargetStrategy>()!;
        foreach (var postProcessor in GlobalObjectManager.ObjectManager.GetList<IPostProcessor>()!)
            if (postProcessor is BaseFinalPostProcessor)
                finalRenderer.AddPostProcessor(postProcessor);
            else
                mainRenderer.PostProcessors.Add(postProcessor);

        RegisterRenderTargetStrategy(finalRenderer, "FINAL");

        foreach (var debugRenderTargets in _debugRenderTargets)
            RegisterRenderTargetStrategy(debugRenderTargets.Item2, debugRenderTargets.Item1);
    }

    public RayLibModule RegisterRenderTargetStrategy(IRenderTargetStrategyRenderer renderTargetStrategy, string tag = "default", bool isDebug = false)
    {
        if (isDebug)
        {
            _debugRenderTargets.Add((tag, renderTargetStrategy));
            return this;
        }

        renderTargetStrategy.Name = tag;
        GlobalObjectManager.ObjectManager.Register<IRenderTargetStrategy>(renderTargetStrategy, tag);
        GlobalObjectManager.ObjectManager.Add(renderTargetStrategy);
        return this;
    }

    public RayLibModule RegisterCustomBuildAction(Action<RayLibModule> action)
    {
        action(this);
        return this;
    }

    public PrimaryLifeCycleTaskWatcher Run()
    {
        if (_useRaylibLog)
            GlobalObjectManager.ObjectManager.Register(new RaylibLog());
        
        // Backwards compatibility
        GlobalObjectManager.ObjectManager.Register<ICamera>(
            GlobalObjectManager.ObjectManager.Get<IRenderTargetStrategy>()!.Camera!);
        GlobalObjectManager.ObjectManager.Register(new RenderService(GlobalObjectManager.ObjectManager));
        var host = GlobalObjectManager.ObjectManager.Get<PrimaryLifeCycleTaskWatcher>()!;
        host.Run();
        return host;
    }
}