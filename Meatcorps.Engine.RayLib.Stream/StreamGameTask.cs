using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Utilities;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.RayLib.Renderer;

namespace Meatcorps.Engine.RayLib.Stream;

public class StreamGameTask: IDisposable
{
    private readonly bool _autoStart;
    private readonly bool _captureEndResult;
    private readonly string _tag;
    private VideoStreamOptions _settings;
    private RenderService _renderService;

    public int Priority { get; }
    public bool Enabled { get; set; } = true;
    public bool IsInitialized { get; private set; }

    private FixedTimer _timestep;
    private bool _streamFrame;

    public VideoStream? Stream { get; private set; } = null;
    public MixedAudioCapture? AudioCapture  { get; private set; } = null;

    private LifeCycleStageHandle[] _handles;
    
    public StreamGameTask(string profile, int priority = 20, bool autoStart = true, bool captureEndResult = true, string tag = "default")
    {
        _autoStart = autoStart;
        _captureEndResult = captureEndResult;
        _tag = tag;
        Priority = priority;
        GlobalObjectManager.ObjectManager.Register(this, tag);
        _settings = GlobalObjectManager.ObjectManager.Get<VideoStreamOptions>(_tag)!;
        _renderService = GlobalObjectManager.ObjectManager.Get<RenderService>()!;

        var host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _handles =
        [
            host.Register(DefaultLifeCycleStages.PostInitialization, PostInitialization, priority, profile, true),
            host.Register(DefaultLifeCycleStages.Update, Update, priority, profile, true),
            host.Register(DefaultLifeCycleStages.PostRender, PostRender, priority, profile, true),
            host.Register(DefaultLifeCycleStages.PreClosing, PreClosing, priority, profile, true),
            host.Register(DefaultLifeCycleStages.AfterClosing, AfterClosing, priority, profile, true),
        ];
    }

    private void PostInitialization(float obj)
    {
        Stream = new VideoStream(_settings);
            
        if (_autoStart)
            Stream?.Start();
        if (_settings.AudioEnabled && Stream != null)
            AudioCapture = new MixedAudioCapture(Stream);

        _timestep = new FixedTimer(1000f / _settings.Fps);
    }

    private void Update(float obj)
    {
        _timestep.Update(obj);
        if (!_streamFrame)
            _streamFrame = _timestep.Output;
    }

    private void PostRender(float obj)
    {
        if (!_captureEndResult || !_streamFrame || Stream == null || !Stream.IsStarted) 
            return;
        
        Stream.Update(_renderService.FinalResult.Id, true);
        _streamFrame = false;
    }

    private void PreClosing(float obj)
    {
        Stream?.Stop();
    }

    private void AfterClosing(float obj)
    {
        AudioCapture?.Dispose();
        AudioCapture = null;
        Stream?.Dispose();
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
        {
            handle.Dispose();
        }
    }
}