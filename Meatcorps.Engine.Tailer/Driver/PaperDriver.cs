using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.Tailer.Rendering;
using Prowl.OrigamiUI;
using Prowl.PaperUI;
using Prowl.Quill;
using Prowl.Vector;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Meatcorps.Engine.Tailer.Driver;

public sealed class PaperDriver : IDisposable
{
    private readonly LifeCycleStageHandle[] _handles;
    private SilkNetRenderer _renderer = null!;
    private TextureSilk _whiteTexture = null!;
    private IWindow _window = null!;
    private GL _gl = null!;
    private Paper _paper = null!;

    public PaperDriver()
    {
        var host = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;

        _handles =
        [
            host.Register(DefaultLifeCycleStages.PostInitialization, Initialize, 10, "*", true),
            host.Register(DefaultLifeCycleStages.PreRender, BeginFrame, 10, "*", true),
            host.Register(DefaultLifeCycleStages.PostRender, EndFrame, 10, "*", true),
            host.Register(DefaultLifeCycleStages.PreClosing, Close, 90, "*", true)
        ];
    }

    private void Initialize(float _)
    {
        var container = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!.ServiceContainer;
        _gl = container.Get<GL>()!;
        _window = container.Get<IWindow>()!;

        var size = _window.Size;
        var framebuffer = _window.FramebufferSize;

        _whiteTexture = TextureSilk.CreateNew(_gl, 1, 1);
        _whiteTexture.SetData(new IntRect(0, 0, 1, 1), [255, 255, 255, 255]);

        _renderer = new SilkNetRenderer(_gl);
        _renderer.Initialize(framebuffer.X, framebuffer.Y, _whiteTexture);

        _paper = new Paper(_renderer, size.X, size.Y, new FontAtlasSettings());

        GlobalObjectManager.ObjectManager.Register(_paper);

        _window.Resize += Resize;
        _window.FramebufferResize += FramebufferResize;
    }

    private void Resize(Vector2D<int> size)
    {
        _paper.SetResolution(size.X, size.Y);
    }

    private void FramebufferResize(Vector2D<int> size)
    {
        if (size.X > 0 && size.Y > 0)
            _renderer.UpdateProjection(size.X, size.Y);
    }

    private void BeginFrame(float deltaTime)
    {
        var dpiScale = _window.FramebufferSize.X / (float)Math.Max(1, _window.Size.X);

        _paper.BeginFrame(deltaTime, dpiScale);
        Origami.BeginFrame(_paper, deltaTime);
    }

    private void EndFrame(float _)
    {
        Origami.EndFrame(_paper);
        _paper.EndFrame();
    }

    private void Close(float _)
    {
        _window.Resize -= Resize;
        _window.FramebufferResize -= FramebufferResize;

        _paper.Canvas.Dispose();
        _whiteTexture.Dispose();
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
            handle.Dispose();
    }
}