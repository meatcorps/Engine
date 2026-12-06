using Meatcorps.Engine.Core.Profiler;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsCycleService
{
    private List<IEcsPreUpdate> _preUpdateServices = new List<IEcsPreUpdate>();
    private List<IEcsUpdate> _updateServices = new List<IEcsUpdate>();
    private List<IEcsLateUpdate> _lateUpdateServices = new List<IEcsLateUpdate>();
    private readonly EcsWorld _world;
    public bool Enabled { get; set; } = true;

    public void Register<T>(T service) where T : IEcsCycleLoop
    {
        if (service is IEcsPreUpdate preUpdate && !_preUpdateServices.Contains(preUpdate))
            _preUpdateServices.Add(preUpdate);
        if (service is IEcsUpdate update && !_updateServices.Contains(update))
            _updateServices.Add(update);
        if (service is IEcsLateUpdate lateUpdate && !_lateUpdateServices.Contains(lateUpdate))
            _lateUpdateServices.Add(lateUpdate);
    }

    public EcsCycleService(EcsWorld world)
    {
        _world = world;
    }
    
    public void PreUpdate(float deltaTime)
    {
        if (!Enabled)
            return;
        
        foreach (var service in _preUpdateServices)
        {
            using (Profiler.Instance.StartProfile(service.GetType(), nameof(PreUpdate)))
            {
                service.PreUpdate(deltaTime);
            }
        }
        
        _world.JobScheduler?.Run();
    }
    
    public void Update(float deltaTime)
    {
        if (!Enabled)
            return;
        
        foreach (var service in _updateServices)
        {
            using (Profiler.Instance.StartProfile(service.GetType(), nameof(Update)))
            {
                service.Update(deltaTime);
            }
        }
    }
    
    public void LateUpdate(float deltaTime)
    {
        if (!Enabled)
            return;
        
        foreach (var service in _lateUpdateServices)
        {
            using (Profiler.Instance.StartProfile(service.GetType(), nameof(LateUpdate)))
            {
                service.LateUpdate(deltaTime);
            }
        }

        _world.CommandBuffer.Flush();
    }

    public void Unregister<T>(T service) where T : IEcsCycleLoop
    {
        if (service is IEcsPreUpdate preUpdate)
            _preUpdateServices.Remove(preUpdate);
        if (service is IEcsUpdate update)
            _updateServices.Remove(update);
        if (service is IEcsLateUpdate lateUpdate)
            _lateUpdateServices.Remove(lateUpdate);
    }
}

public interface IEcsPreUpdate : IEcsCycleLoop
{
    void PreUpdate(float deltaTime);
}
public interface IEcsUpdate : IEcsCycleLoop
{
    void Update(float deltaTime);
}
public interface IEcsLateUpdate : IEcsCycleLoop
{
    void LateUpdate(float deltaTime);
}

public interface IEcsCycleLoop
{
}