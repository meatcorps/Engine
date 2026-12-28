using System.Numerics;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.RayLib.Abstractions;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Resources;

public class DefaultAssetLoaderScene: BaseScene
{
    private Dispatcher _dispatcher;
    public override string Profile { get; set; }

    public DefaultAssetLoaderScene(string profile)
    {
        Profile = profile;
    }
        
    protected override void OnInitialize()
    {
        _dispatcher = GlobalObjectManager.ObjectManager.Get<Dispatcher>()!;
    }

    protected override void OnUpdate(float deltaTime)
    {
    }

    protected override void OnDraw()
    {
        var done = _dispatcher.TotalTasksCompleted;
        var total = _dispatcher.TotalTasks;
        var normal = _dispatcher.Progress;
        var width = Raylib.GetScreenWidth();
        var height = Raylib.GetScreenHeight();
        
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawText($"Loading... [{done}/{total}]", 16, 16, 32, Color.White);
        Raylib.DrawRectangleLinesEx(
            new Rectangle(new Vector2(16, height / 2f - 16), new Vector2(width - 32, 32)), 2,
            Color.White);
        Raylib.DrawRectangleRec(
            new Rectangle(new Vector2(20, height / 2f - 12), new Vector2((width - 40) * normal, 24)),
            Color.White);
        base.OnDraw();
    }

    protected override void OnDispose()
    {
    }
}