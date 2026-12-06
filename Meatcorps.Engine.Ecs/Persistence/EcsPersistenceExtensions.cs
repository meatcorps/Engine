using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Persistence;

public static class EcsPersistenceExtensions
{
    internal static bool CanBeSerialized(this EcsWorld world, int entityId)
    {
        var entity = new EcsEntity(world.Id, entityId);
        var type = EcsPersistenceService.EcsDoNotSerializeType;
        if (entity.World.Registry.EntityComponents.ComponentSparseSet[entityId].Has(type.Index))
            return false;
        
        if (entity.World.TreeService.GetParentWithComponent(entityId, type) > 0)
            return false;
        
        return true;
    }
}