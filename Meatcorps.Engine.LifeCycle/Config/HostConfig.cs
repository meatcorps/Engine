using Meatcorps.Engine.Core.Interfaces.Config;
using Meatcorps.Engine.Core.ObjectManager;

namespace Meatcorps.Engine.LifeCycle.Config;

public interface IHostConfig
{
    public int WindowWidth { get; set; }
    public int WindowHeight { get; set; }
    public bool Fullscreen { get; set; }
    public int MonitorIndex { get; set; }
    public bool Borderless { get; set; }
    public bool BorderlessX { get; set; }
    public bool BorderlessY { get; set; }
    public bool VSync { get; set; }
    public int FrameRate { get; set; }
}

public class HostConfigFromFile: IHostConfig
{
    private readonly IHostConfig _defaultConfig;
    private readonly IUniversalConfig _config;
    private const string GROUP_NAME = "Graphics";

    public int WindowWidth
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(WindowWidth), _defaultConfig.WindowWidth); 
        set => _config.Set(GROUP_NAME, nameof(WindowWidth), value);
    }
    public int WindowHeight
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(WindowHeight), _defaultConfig.WindowHeight); 
        set => _config.Set(GROUP_NAME, nameof(WindowHeight), value);
    }

    public bool Fullscreen
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(Fullscreen), _defaultConfig.Fullscreen); 
        set => _config.Set(GROUP_NAME, nameof(Fullscreen), value);
    }

    public int MonitorIndex
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(MonitorIndex), _defaultConfig.MonitorIndex); 
        set => _config.Set(GROUP_NAME, nameof(MonitorIndex), value);
    }

    public bool Borderless
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(Borderless), _defaultConfig.Borderless); 
        set => _config.Set(GROUP_NAME, nameof(Borderless), value);
    }

    public bool BorderlessX
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(BorderlessX), _defaultConfig.BorderlessX); 
        set => _config.Set(GROUP_NAME, nameof(BorderlessX), value);
    }

    public bool BorderlessY
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(BorderlessY), _defaultConfig.BorderlessY); 
        set => _config.Set(GROUP_NAME, nameof(BorderlessY), value);
    }

    public bool VSync
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(VSync), _defaultConfig.VSync); 
        set => _config.Set(GROUP_NAME, nameof(VSync), value);
    }

    public int FrameRate
    {
        get => _config.GetOrDefault(GROUP_NAME, nameof(FrameRate), _defaultConfig.FrameRate); 
        set => _config.Set(GROUP_NAME, nameof(FrameRate), value);
    }  
    
    public HostConfigFromFile(IHostConfig defaultConfig)
    {
        _defaultConfig = defaultConfig;
        _config = GlobalObjectManager.ObjectManager.Get<IUniversalConfig>()!;
    }
}

public record HostConfig: IHostConfig
{
    public int WindowWidth { get; set; } = 1920;
    public int WindowHeight { get; set; } = 1080;
    public bool Fullscreen { get; set; } = false;
    public int MonitorIndex { get; set; } = -1;
    public bool Borderless { get; set; } = false;
    public bool BorderlessX { get; set; } = false;
    public bool BorderlessY { get; set; } = false;
    public bool VSync { get; set; } = true;
    public int FrameRate { get; set; } = 60;
}