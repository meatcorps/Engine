using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.RayLib.Abstractions;

namespace Meatcorps.Engine.RayLib.Scenes;

public class RaylibSceneManager: IBackgroundService
{
    private HostLifeCycleBase _stageManager;
    private Dictionary<string, RaylibSceneCollection> _sceneCollection = new();

    public void Initialize()
    {
        _stageManager = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
    }

    public void SwitchScene(BaseScene scene, string name = "default")
    {
        if (_sceneCollection.TryGetValue(name, out var collection))
        {
            collection.Scene.Dispose();
            GlobalObjectManager.ObjectManager.Remove(collection.Scene, name);
            foreach (var handle in collection.Handles)
                handle.Dispose();
        }
        
        _sceneCollection[name] = new RaylibSceneCollection
        {
            Scene = scene,
            Handles = [
                _stageManager.Register(DefaultLifeCycleStages.PreUpdate, scene.PreUpdate, 50, true),
                _stageManager.Register(DefaultLifeCycleStages.Update, scene.Update, 50, true),
                _stageManager.Register(DefaultLifeCycleStages.Update, scene.AlwaysUpdate, 51, true),
                _stageManager.Register(DefaultLifeCycleStages.LateUpdate, scene.LateUpdate, 50, true),
                _stageManager.Register(DefaultLifeCycleStages.Render, scene.Draw, 50, true)
            ]
        };
        
        scene.Initialize();
    }

    public void LateUpdate(float deltaTime)
    {
    }

    public void Update(float deltaTime)
    {
    }

    public void PreUpdate(float deltaTime)
    {
    }
}

public record RaylibSceneCollection
{
    public BaseScene Scene { get; init; }
    public LifeCycleStageHandle[] Handles { get; init; }
}