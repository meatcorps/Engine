using Meatcorps.Engine.Core.Interfaces.Services;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.LifeCycle;
using Meatcorps.Engine.LifeCycle.Data;
using Meatcorps.Engine.RayLib.Abstractions;

namespace Meatcorps.Engine.RayLib.Scenes;

public class RaylibSceneManager
{
    private HostLifeCycleBase _stageManager;
    private Dictionary<string, RaylibSceneCollection> _sceneCollection = new();

    public RaylibSceneManager()
    {
        _stageManager = GlobalObjectManager.ObjectManager.Get<HostLifeCycleBase>()!;
        
        _stageManager.Register(DefaultLifeCycleStages.BeforeUpdate, CheckForInitializedScene, 50, "*", true);
    }

    private void CheckForInitializedScene(float obj)
    {
        foreach (var sceneCollection in _sceneCollection.Values)
        {
            if (sceneCollection.Scene.Profile != _stageManager.Profile || sceneCollection.IsInitialized)
                continue;
            
            sceneCollection.IsInitialized = true;
            sceneCollection.Scene.Initialize();

            foreach (var handle in sceneCollection.Handles)
            {
                handle.SetEnabled(true);
            }
        }
    }

    public void SwitchScene(BaseScene scene, string name = "default")
    {
        if (_sceneCollection.TryGetValue(name, out var collection))
        {
            GlobalObjectManager.ObjectManager.Unregister<BaseScene>(name);
            foreach (var handle in collection.Handles)
                handle.Dispose();
        }
        
        GlobalObjectManager.ObjectManager.Register<BaseScene>(scene, name);
        
        _sceneCollection[name] = new RaylibSceneCollection
        {
            Scene = scene,
            Handles = [
                _stageManager.Register(DefaultLifeCycleStages.PreUpdate, scene.PreUpdate, 50, scene.Profile, false),
                _stageManager.Register(DefaultLifeCycleStages.Update, scene.Update, 50, scene.Profile, false),
                _stageManager.Register(DefaultLifeCycleStages.Update, scene.AlwaysUpdate, 51, scene.Profile, false),
                _stageManager.Register(DefaultLifeCycleStages.LateUpdate, scene.LateUpdate, 50, scene.Profile, false),
                _stageManager.Register(DefaultLifeCycleStages.AfterUpdate, _ => scene.RegisterForRender(), 50, scene.Profile, false),
                _stageManager.Register(DefaultLifeCycleStages.Render, scene.Draw, 50, scene.Profile, false)
            ]
        };
    }
}

public record RaylibSceneCollection
{
    public BaseScene Scene { get; init; }
    public bool IsInitialized { get; set; }
    public LifeCycleStageHandle[] Handles { get; init; }
}