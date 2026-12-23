using System.Numerics;
using Meatcorps.Engine.Core.Data;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Core.Profiler;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.RayLib.Interfaces;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Renderer;

/// <summary>
/// Manages the rendering pipeline and integrates rendering strategies, allowing for customizable scene layers,
/// game object layers, and background color configurations. Provides methods to set render targets, register
/// renderable objects, and orchestrate the rendering process.
/// </summary>
public sealed class RenderService: IDisposable
{
    private readonly int _gameObjectLayers;

    private readonly IRenderTargetStrategy _presentationRenderTargetStrategy;
    private readonly List<IRenderTargetStrategyRenderer> _renderTargetStrategies;
    private readonly List<IBeforeDraw> _beforeDraws = new();
    private readonly int _sceneLayers;
    private LifeCycleStageHandle[] _lifeCycleStageHandles;

    public Texture2D FinalResult => _presentationRenderTargetStrategy.Result;

    private RenderTexture2D? _renderTexture;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="RenderService"/> class.
    /// </summary>
    /// <param name="objectManager">
    /// The object manager used to resolve registered <see cref="IRenderTargetStrategy"/> instances
    /// and the final render target.
    /// </param>
    /// <param name="sceneLayers">
    /// The number of scene layers supported by the renderer. Defaults to <c>2</c>.
    /// </param>
    /// <param name="gameObjectLayers">
    /// The number of game object layers available within each scene layer. Defaults to <c>16</c>.
    /// </param>
    public RenderService(ObjectManager objectManager, int sceneLayers = 2, int gameObjectLayers = 16, string profile = "default")
    {
        _sceneLayers = sceneLayers;
        _gameObjectLayers = gameObjectLayers;

        _renderTargetStrategies = new List<IRenderTargetStrategyRenderer>();

        _presentationRenderTargetStrategy = objectManager.Get<IRenderTargetStrategy>("FINAL") ??
                                    new BasicScreenRenderTarget().SetFullScreen();
        
        SetRenderTargets(objectManager.GetList<IRenderTargetStrategyRenderer>()!);

        var lifecycleHost = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        _lifeCycleStageHandles = [
            lifecycleHost.Register(DefaultLifeCycleStages.LateUpdate, Update, 52, profile, true),
            lifecycleHost.Register(DefaultLifeCycleStages.PreRender, PreRender, 1, "*", true),
            lifecycleHost.Register(DefaultLifeCycleStages.Render, _ => Render(), 52, profile, true),
            lifecycleHost.Register(DefaultLifeCycleStages.PostRender, PostRender, 1, "*", true),
        ];
    }

    private void PreRender(float obj)
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(BackgroundColor);
    }

    private void PostRender(float obj)
    {
        Raylib.EndDrawing();
    }

    public IRenderTargetStrategy PrimaryRenderTargetStrategy { get; private set; }

    /// <summary>
    /// Gets or sets the background color used when clearing the render texture and final output.
    /// </summary>
    public Color BackgroundColor { get; set; } = Color.Black;

    /// <summary>
    /// Configures the render targets used by the rendering pipeline.
    /// If no collection is provided, the strategies are loaded from the global object manager.
    /// The final render target is always appended last to ensure it is rendered after all intermediate targets.
    /// </summary>
    /// <param name="renderTargetStrategies">
    /// The render target strategies to register, or <c>null</c> to use the globally registered strategies.
    /// </param>
    public void SetRenderTargets(IEnumerable<IRenderTargetStrategyRenderer>? renderTargetStrategies = null)
    {
        renderTargetStrategies ??= GlobalObjectManager.ObjectManager.GetList<IRenderTargetStrategyRenderer>()!;

        _renderTargetStrategies.Clear();
        _renderTargetStrategies.AddRange(renderTargetStrategies);

        foreach (var renderTargetStrategy in _renderTargetStrategies)
            renderTargetStrategy.Setup(_sceneLayers, _gameObjectLayers);

        PrimaryRenderTargetStrategy = _renderTargetStrategies.First();
    }
    
    /// <summary>
    /// Registers a pre-draw hook that will be executed before the render pass.
    /// </summary>
    /// <param name="preDraw"></param>
    public void RegisterPreDraw(IBeforeDraw preDraw)
    {
        if (_beforeDraws.Contains(preDraw)) 
            return;
        _beforeDraws.Add(preDraw);
    }

    /// <summary>
    /// Registers a renderer for drawing during the next render pass.
    /// The renderer is placed into the appropriate render target, scene layer, and object layer bucket.
    /// </summary>
    /// <param name="gameObject">The renderer to register.</param>
    /// <exception cref="Exception">
    /// Thrown when the renderer's scene layer or object layer is outside the configured bounds.
    /// </exception>
    public void RegisterRender(IRenderer gameObject)
    {
        if (gameObject.RenderTarget == null)
            gameObject.RenderTarget = _renderTargetStrategies.First();

        ((IRenderTargetStrategyRenderer)gameObject.RenderTarget).RegisterRenderer(gameObject);
    }

    /// <summary>
    /// Updates the cameras associated with all registered render target strategies.
    /// </summary>
    /// <param name="deltaTime">The elapsed time since the previous update, in seconds.</param>
    public void Update(float deltaTime)
    {
        foreach (var renderer in _renderTargetStrategies)
            renderer.Camera?.Update(deltaTime, renderer);
    }

    /// <summary>
    /// Sets the presentation viewport to a fixed size in pixels.
    /// </summary>
    /// <param name="viewport"></param>
    public void SetPresentationViewportPixels(RectF viewport)
    {
        _presentationRenderTargetStrategy.Bounds = viewport;
        _presentationRenderTargetStrategy.UsePercentage = false;
    } 
    
    /// <summary>
    /// Sets the presentation viewport to a percentage of the screen size.
    /// </summary>
    /// <param name="viewport"></param>
    public void SetPresentationViewportPercent(RectF viewport)
    {
        _presentationRenderTargetStrategy.Bounds = viewport;
        _presentationRenderTargetStrategy.UsePercentage = true;
    } 
    
    /// <summary>
    /// Resets the presentation viewport to its default state.
    /// </summary>
    public void ResetPresentationViewport()
    {
        _presentationRenderTargetStrategy.Bounds = new RectF(0, 0, 1, 1);
        _presentationRenderTargetStrategy.UsePercentage = true;
    }
    
    /// <summary>
    /// Executes the rendering pipeline for all configured render targets.
    /// Intermediate targets are rendered first, and the final render target composites the generated texture to the screen.
    /// </summary>
    public void Render()
    {
        foreach (var beforeDraw in _beforeDraws)
            beforeDraw.PreDraw();
        
        SetupRenderTexture();
        var presentationRenderDone = false;
        foreach (var renderTargetStrategy in _renderTargetStrategies)
        {
            var presentationRenderer = renderTargetStrategy == _presentationRenderTargetStrategy;
            
            if (presentationRenderer)
            {
                renderTargetStrategy.ScreenSizeOverride = new PointInt(_renderTexture!.Value.Texture.Width,
                    _renderTexture.Value.Texture.Height);
                renderTargetStrategy.BeginRender(BackgroundColor);
                Raylib.BeginBlendMode(BlendMode.AlphaPremultiply);
                Raylib.DrawTexturePro(
                    _renderTexture!.Value.Texture,
                    new Rectangle(0, 0, _renderTexture.Value.Texture.Width, -_renderTexture.Value.Texture.Height),
                    new Rectangle(0, 0, _renderTexture.Value.Texture.Width, _renderTexture.Value.Texture.Height),
                    Vector2.Zero, 0f, Color.White
                );
                Raylib.EndBlendMode();
                presentationRenderDone = true;
                renderTargetStrategy.ScreenSizeOverride = null;

                using (Profiler.Instance.StartProfile(GetType(), renderTargetStrategy.Name,
                           renderTargetStrategy.GetType()))
                {
                    renderTargetStrategy.EndRender();
                }

                continue;
            }

            if (!presentationRenderDone)
                renderTargetStrategy.ScreenSizeOverride =
                    new PointInt(_renderTexture!.Value.Texture.Width, _renderTexture!.Value.Texture.Height);
            
            renderTargetStrategy.BeginRender(new Color(0, 0, 0, 0));

            renderTargetStrategy.Render();

            using (Profiler.Instance.StartProfile(GetType(), renderTargetStrategy.Name, renderTargetStrategy.GetType())) {
                renderTargetStrategy.EndRender(presentationRenderDone ? null : _renderTexture);
            }
        }
    }

    private void SetupRenderTexture()
    {
        var screenSize = new PointInt(_presentationRenderTargetStrategy.RenderWidth, _presentationRenderTargetStrategy.RenderHeight);

        if (_renderTexture == null || _renderTexture.Value.Texture.Width != screenSize.X ||
            _renderTexture.Value.Texture.Height != screenSize.Y)
        {
            if (_renderTexture is not null)
                Raylib.UnloadRenderTexture(_renderTexture.Value);

            _renderTexture = Raylib.LoadRenderTexture(screenSize.X, screenSize.Y);
            Raylib.SetTextureFilter(_renderTexture.Value.Texture, TextureFilter.Point);
        }

        Raylib.BeginTextureMode(_renderTexture.Value);
        Raylib.ClearBackground(BackgroundColor);
        Raylib.EndTextureMode();
    }

    /// <summary>
    /// Releases the lifecycle stage registrations associated with this render service.
    /// </summary>
    /// <remarks>
    /// Disposes each registered lifecycle stage handle, removing the render service callbacks from the host lifecycle.
    /// </remarks>
    public void Dispose()
    {
        foreach (var lifeCycleStageHandle in _lifeCycleStageHandles)
            lifeCycleStageHandle.Dispose();
    }
}