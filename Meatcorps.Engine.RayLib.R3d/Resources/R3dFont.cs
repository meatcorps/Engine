using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.LifeCycle.Interfaces;
using Meatcorps.Engine.RayLib.Interfaces;
using Meatcorps.Engine.RayLib.R3d.Data;
using Meatcorps.Engine.RayLib.R3d.Interfaces;
using Meatcorps.Engine.RayLib.Resources;
using R3D_cs;

namespace Meatcorps.Engine.RayLib.R3d.Resources;

public sealed class R3dFont : IAfterInitialize, IR3dDispose
{
    private readonly string _path;
    private TextFont _data;
    private R3dSettings? _settings = null;

    public ref TextFont DataRef => ref _data;

    private R3dFont(string path)
    {
        _path = path;
        GlobalObjectManager.ObjectManager.RegisterList<IAfterInitialize>();
        GlobalObjectManager.ObjectManager.Add<IAfterInitialize>(this);
        GlobalObjectManager.ObjectManager.Register(this, path.Replace("\\", "/"));
        GlobalObjectManager.ObjectManager.RegisterList<IR3dDispose>();
        GlobalObjectManager.ObjectManager.Add<IR3dDispose>(this);
    }
    
    public static R3dFont Register(string path)
    {
        return new R3dFont(path);
    }

    public void LoadDispatch(Dispatcher dispatcher)
    {
        dispatcher.DispatchTask(async () =>
        {
            var resource = GlobalObjectManager.ObjectManager.Get<IRaylibResource>()!;
            if (resource.Exists(_path))
            {
                await dispatcher.AddTaskToMainThread(() =>
                {
                    var data = resource.LoadBytes(_path);
                    _data = R3D.LoadTextFontFromMemory(data.AsSpan());
                });
            } else 
                throw new Exception($"3D font resource not found: " + _path);
        }, () => { });
    }

    public void DisposeR3d()
    {
        R3D.UnloadTextFont(_data);
    }
}