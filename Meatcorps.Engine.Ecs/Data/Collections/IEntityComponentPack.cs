using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Data.Collections;

public interface IEntityComponentPack
{
    EcsEntity Entity { get; }
    EcsEntity ExistingEntity { get; }
    void Place(EcsWorld world);
}