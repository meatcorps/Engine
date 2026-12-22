using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;

namespace Meatcorps.Engine.Jobs.Async;

public class GameTaskBackgroundService: IBackgroundService, IDisposable
{
    public static void Load()
    {
        _ = new GameTaskBackgroundService();
    }
    
    private GameTaskBackgroundService()
    {
        GlobalObjectManager.ObjectManager.Add<IBackgroundService>(this);
    }

    public void Initialize()
    {
        
    }

    public void PreUpdate(float deltaTime)
    {
    }

    public void Update(float deltaTime)
    {
        GameTaskRunner.Instance.RunNextFrame();
    }

    public void LateUpdate(float deltaTime)
    {
    }

    public void Dispose()
    {
        GameTaskRunner.Instance.CancelAllTasks();
    }
}