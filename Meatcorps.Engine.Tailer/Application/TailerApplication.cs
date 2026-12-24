using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Prowl.PaperUI;
using Prowl.Vector;

namespace Meatcorps.Engine.Tailer.Application;

public sealed class TailerApplication : IDisposable
{
    private readonly LifeCycleStageHandle[] _handles;
    private Paper _paper = null!;

    public TailerApplication()
    {
        var host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _handles =
        [
            host.Register(DefaultLifeCycleStages.PostInitialization, Initialize, 50, "*", true),
            host.Register(DefaultLifeCycleStages.Render, Render, 50, "default", true)
        ];
    }

    private void Initialize(float _)
    {
        _paper = GlobalObjectManager.ObjectManager.Get<Paper>()!;
    }

    private void Render(float _)
    {
        _paper.Box("Test")
            .Width(400)
            .Height(200)
            .Rounded(16)
            .BackgroundColor(Color32.FromArgb(255, 100, 50, 200));
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
            handle.Dispose();
    }
}