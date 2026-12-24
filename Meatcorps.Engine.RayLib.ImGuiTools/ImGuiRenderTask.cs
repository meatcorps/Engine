using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.RayLib.Enums;
using Meatcorps.Engine.RayLib.Game;
using Meatcorps.Engine.RayLib.Interfaces;
using Meatcorps.Engine.RayLib.Renderer;

namespace Meatcorps.Engine.RayLib.ImGuiTools;

public sealed class ImGuiRenderTask: IDisposable
{
    private ImGuiManager _manager = null!;
    private RenderService _renderService = null!;
    private readonly LifeCycleStageHandle _handleLoad;
    private readonly LifeCycleStageHandle _handleRender;

    public ImGuiRenderTask()
    {
        _manager = GlobalObjectManager.ObjectManager.Get<ImGuiManager>()!;
        
        _handleLoad = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!
            .Register(DefaultLifeCycleStages.PostInitialization, LoadRenderer, 50, "*", true);
        _handleRender = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!
            .Register(DefaultLifeCycleStages.AfterUpdate, RegisterRender, 51, "default", true);
    }

    private void LoadRenderer(float obj)
    {
        _renderService = GlobalObjectManager.ObjectManager.Get<RenderService>()!;
    }

    private void RegisterRender(float obj)
    {
        _renderService.RegisterRender(_manager);
    }

    public void Dispose()
    {
        _handleLoad.Dispose();
        _handleRender.Dispose();
    }
}