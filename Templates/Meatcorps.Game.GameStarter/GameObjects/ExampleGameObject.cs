using System.Numerics;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Game.GameStarter.GameObjects.Abstractions;
using Microsoft.Extensions.Logging;
using Raylib_cs;

namespace Meatcorps.Game.GameStarter.GameObjects;

public class ExampleGameObject: ResourceGameObject
{
    private readonly ILogger<ExampleGameObject> _logger;

    public ExampleGameObject()
    {
        _logger = LoggingService.GetLogger<ExampleGameObject>();
    }
    
    protected override void OnInitialize()
    {
        // do something!
        _logger.LogDebug("Hello world!");
        base.OnInitialize();
    }

    protected override void OnUpdate(float deltaTime)
    {
    }

    protected override void OnDraw()
    {
        Raylib.DrawTextEx(Fonts.GetFont(), "Hello world!", new Vector2(64, 64), 16, 1, Color.White);
        base.OnDraw();
    }

    protected override void OnDispose()
    {
    }
}