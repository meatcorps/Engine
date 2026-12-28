using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.LifeCycle.Interfaces;
using Meatcorps.Engine.RayLib.Interfaces;

namespace Meatcorps.Engine.RayLib.Resources;

public class UniversalResourceLoader: IAfterInitialize
{
    private readonly Action _onLoaded;
    public int TotalResources => 0;
    public int ResourcesLoaded => 0;

    public UniversalResourceLoader(Action onLoaded)
    {
        _onLoaded = onLoaded;
    }

    public void LoadDispatch(Dispatcher dispatcher)
    {
        _onLoaded();
    }
}