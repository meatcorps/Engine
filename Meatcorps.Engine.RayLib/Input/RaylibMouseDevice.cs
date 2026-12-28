using Meatcorps.Engine.Core.Interfaces.Config;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Storage.Data;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Input;

public sealed class RaylibMouseDevice: IDisposable
{
    private readonly LifeCycleStageHandle[] _lifeCycleStageHandles;
    private readonly IUniversalConfig _config;
    private bool _disableMouseCursor;

    public RaylibMouseDevice()
    {
        var lifecycleHost = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _config = GlobalObjectManager.ObjectManager.Get<IUniversalConfig>() ?? new BasicConfig();
        
        _lifeCycleStageHandles =
        [
            lifecycleHost.Register(DefaultLifeCycleStages.PostInitialization, CheckMouseConfig, 0, "*", true),
            lifecycleHost.Register(DefaultLifeCycleStages.AfterUpdate, SetMouseBehaviour, 0, "*", true)
        ];
    }

    private void CheckMouseConfig(float _)
    {
        if (_config.GetOrDefault("General", "HideMouseCursor", false))
            Raylib.HideCursor();

        _disableMouseCursor = _config.GetOrDefault("General", "DisableMouseCursor", true);
    }

    private void SetMouseBehaviour(float _)
    {
        if (_disableMouseCursor)
            Raylib.DisableCursor();
    }


    public void Dispose()
    {
        foreach (var handle in _lifeCycleStageHandles)
            handle.Dispose();
    }
}