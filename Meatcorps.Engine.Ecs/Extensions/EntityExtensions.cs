using System.Text;
using Meatcorps.Engine.Core.ObjectManager;
using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;
using Microsoft.Extensions.Logging;

namespace Meatcorps.Engine.Ecs.Extensions;

public static class EntityExtensions
{
    public static bool TryGetEntityById(this EcsWorld world, int entityId, out EcsEntity entity)
    {
        entity = default;
        if (!world.Registry.Entities.ContainsUnsafe(entityId))
            return false;
        
        entity = world.GetEntityById(entityId);
        return true;
    }
    
    public static string DebugInfo(this EcsEntity entity)
    {
        if (entity.IsAlive == false)
            return "Entity is not alive";
        var sb = new StringBuilder();
        sb.Append($"Entity ID: {entity.Id}, World ID: {entity.WorldId}, Components: ");
        try
        {
            if (!entity.World.Registry.EntityComponents.ComponentSparseSet.ContainsUnsafe(entity.Id))
            {
                sb.Append("Empty...");
            }
            else
                entity.World.Registry.EntityComponents.ComponentSparseSet[entity.Id].GetAllFlags(index =>
                {
                    var item = (IComponentSparseSetInternal)entity.World.Registry.Get(EcsComponentRegistry.GetComponentUnsafe(index));
                    var type = EcsComponentRegistry.GetComponentUnsafe(index);
                    sb.Append($"({type.Index}){type.Type.Name} \"{item.GetComponent(entity.Id).ToString()}\" ,");
                });
        }
        catch (Exception ex)
        {
            GlobalObjectManager.ObjectManager.Get<ILogger>()!.LogError(ex, "Entity debuginfo error");
        }

        return sb.ToString();
    }
}