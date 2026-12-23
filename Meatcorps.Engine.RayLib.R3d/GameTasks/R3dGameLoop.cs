using Meatcorps.Engine.Core.Data;
using Meatcorps.Engine.Core.Interfaces.Config;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.RayLib.R3d.Data;
using Meatcorps.Engine.RayLib.R3d.Interfaces;
using Meatcorps.Engine.RayLib.Renderer;
using R3D_cs;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.R3d.GameTasks;

public class R3dGameLoop: IConfigChangeTracker
{
    private R3dSettings _settings = null!;
    private RenderService _renderService = null!;
    private IUniversalConfig _config = null!;
    
    public int Priority { get; }
    public bool Enabled { get; set; } = true;
    public bool IsInitialized { get; private set; }
    
    private LifeCycleStageHandle[] _lifeCycleStageHandles;

    public R3dGameLoop(string profile)
    {
        GlobalObjectManager.ObjectManager.RegisterList<IR3dDispose>();
        _settings = GlobalObjectManager.ObjectManager.Get<R3dSettings>()!;
        _renderService = GlobalObjectManager.ObjectManager.Get<RenderService>()!;
        _config = GlobalObjectManager.ObjectManager.Get<IUniversalConfig>()!;
        GlobalObjectManager.ObjectManager.Add<IConfigChangeTracker>(this);
        var host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _lifeCycleStageHandles =
        [
            host.Register(DefaultLifeCycleStages.PreInitialization, PreInitialization, 49, profile, true),
            host.Register(DefaultLifeCycleStages.PostInitialization, PostInitialization, 49, profile, true),
            host.Register(DefaultLifeCycleStages.BeforeUpdate, BeforeUpdate, 49, profile, true),
            host.Register(DefaultLifeCycleStages.PreClosing, PreClosingWindow, 49, profile, true),
        ];
    }

    private void PreInitialization(float obj)
    {
        if (Enum.TryParse<AntiAliasingMode>(_config.GetOrDefault("Graphics", "AntiAliasingMode", _settings.AntiAliasingMode.Value.ToString()), out var aaMode))
            _settings.AntiAliasingMode.Value = aaMode;
        if (Enum.TryParse<AntiAliasingPreset>(_config.GetOrDefault("Graphics", "AntiAliasingPreset", _settings.AntiAliasingPreset.Value.ToString()), out var aaPreset))
            _settings.AntiAliasingPreset.Value = aaPreset;
    }

    private void PostInitialization(float obj)
    {
        UpdateRenderSize();
        _settings.InitializeAll();
    }

    private void BeforeUpdate(float obj)
    {
        UpdateRenderSize();
        _settings.RenderBufferSize.Apply();
    }

    private void PreClosingWindow(float obj)
    {
        var disposables =
            GlobalObjectManager.ObjectManager.GetList<IR3dDispose>();

        if (disposables != null)
        {
            for (var i = disposables.Count - 1; i >= 0; i--)
                disposables[i].DisposeR3d();
        }
        R3D.Close();
    }

    private void UpdateRenderSize()
    {
        var width = Raylib.GetScreenWidth();
        var height = Raylib.GetScreenHeight();
        switch (_settings.RenderBufferSizeMode.Value)
        {
            case RenderBufferSizeModeEnum.WindowSize:
                if (width > 10 && height > 10)
                    _settings.RenderBufferSize.Value = new PointInt(width, height);
                break;
            case RenderBufferSizeModeEnum.RenderStrategy:
                var primary = _renderService.PrimaryRenderTargetStrategy;
                if (primary.RenderWidth > 0 && primary.RenderHeight > 0)
                    _settings.RenderBufferSize.Value = new PointInt(primary.RenderWidth, primary.RenderHeight);
                break;
            case RenderBufferSizeModeEnum.Custom:
                if (_settings.RenderBufferSize.Value.X <= 0 || _settings.RenderBufferSize.Value.Y <= 0)
                    throw new ArgumentOutOfRangeException(nameof(_settings.RenderBufferSize), "Render buffer size must be greater than zero both on the X and Y axis when using custom render buffer size");
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public void ConfigChanged(string group, string key, object value)
    {
        if (group != "Graphics")
            return;
        if (key == "AntiAliasingPreset")
        {
            if (Enum.TryParse<AntiAliasingPreset>(
                    _config.GetOrDefault("Graphics", "AntiAliasingPreset",
                        _settings.AntiAliasingPreset.Value.ToString()), out var aaPreset))
            {
                _settings.AntiAliasingPreset.Value = aaPreset;
                _settings.AntiAliasingPreset.Apply();
            }
        }
        else if (key == "AntiAliasingMode")
        {
            if (Enum.TryParse<AntiAliasingMode>(
                    _config.GetOrDefault("Graphics", "AntiAliasingMode", _settings.AntiAliasingMode.Value.ToString()),
                    out var aaMode))
            {
                _settings.AntiAliasingMode.Value = aaMode;
                _settings.AntiAliasingMode.Apply();
            }
        }
    }
}