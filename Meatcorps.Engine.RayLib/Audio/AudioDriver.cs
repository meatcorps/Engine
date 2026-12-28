using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.LifeCycle.Interfaces;
using Meatcorps.Engine.RayLib.Interfaces;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Audio;

public sealed class AudioDriver: IDisposable
{
    private bool _audioDeviceInitialized;
    private readonly LifeCycleStageHandle[] _lifeCycleStageHandles;
    
    public AudioDriver()
    {
        var lifecycleHost = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        
        _lifeCycleStageHandles =
        [
            lifecycleHost.Register(DefaultLifeCycleStages.PostInitialization, CheckAudioDevice, 0, "*", true),
            lifecycleHost.Register(DefaultLifeCycleStages.AfterClosing, CloseAudioDevice, 0, "*", true)
        ];
    }

    private void CheckAudioDevice(float _)
    {
        if (GlobalObjectManager.ObjectManager.GetList<IAfterInitialize>()!.Any(x => x is IAudioInitNeeded))
            if (!Raylib.IsAudioDeviceReady())
            {
                Raylib.InitAudioDevice();
                _audioDeviceInitialized = true;
            }
    }

    private void CloseAudioDevice(float _)
    {
        if (_audioDeviceInitialized)
            Raylib.CloseAudioDevice();
    }

    public void Dispose()
    {
        foreach (var handle in _lifeCycleStageHandles)
            handle.Dispose();
    }
}