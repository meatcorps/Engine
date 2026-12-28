using Meatcorps.Engine.Jobs;

namespace Meatcorps.Engine.LifeCycle.Interfaces;

public interface IAfterInitialize
{
    void LoadDispatch(Dispatcher dispatcher);
}