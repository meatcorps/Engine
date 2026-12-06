using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Providers.Query;

public class ComponentCollectionManager: IDisposable
{
    private readonly Dictionary<ComponentsSignature, ComponentCollectionProvider> _componentProviders = new (32);
    private EcsRegistry _registry;
    
    public ComponentCollectionManager(EcsRegistry registry)
    {
        _registry = registry;
    }
    
    public ComponentCollectionProvider GetProvider(ComponentsSignature signature)
    {
        if (!_componentProviders.TryGetValue(signature, out var provider))
        {
            provider = new ComponentCollectionProvider(_registry, signature);
            _componentProviders.Add(signature, provider);
        }
        
        return provider;
    }

    public void Clear()
    {
        foreach (var provider in _componentProviders.Values)
            provider.Clear();
    }
    
    public void Dispose()
    {
        foreach (var provider in _componentProviders.Values)
            provider.Dispose();
        
        _componentProviders.Clear();
    }
}