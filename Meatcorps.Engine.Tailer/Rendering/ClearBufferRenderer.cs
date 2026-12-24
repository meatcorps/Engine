using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Silk.NET.OpenGL;

namespace Meatcorps.Engine.Tailer.Rendering;

public class ClearBufferRenderer: IDisposable
{
    private LifeCycleStageHandle _handleRender;
    private LifeCycleStageHandle _handleInit;
    private readonly HostLifeCycleBase _host;
    private GL _gl;

    public ClearBufferRenderer()
    {
        _host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _handleInit = _host.Register(DefaultLifeCycleStages.PostInitialization, Initialize, 10, "*", true);
        _handleRender = _host.Register(DefaultLifeCycleStages.PreRender, ClearScreen, 0,
            "*", true);
    }

    private void Initialize(float obj)
    {
        _gl = _host.ServiceContainer.Get<GL>()!;
    }

    private void ClearScreen(float _)
    {
        _gl.ClearColor(0.08f, 0.08f, 0.10f, 1f);

        _gl.Clear(ClearBufferMask.ColorBufferBit |
                  ClearBufferMask.DepthBufferBit |
                  ClearBufferMask.StencilBufferBit);
    }

    public void Dispose()
    {
        _handleInit.Dispose();
        _handleRender.Dispose();
    }
}