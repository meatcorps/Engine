using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;
using MessagePack;

namespace Meatcorps.Engine.Ecs.Persistence.Serializers;

public class ComponentTypeSerializer: ISerializeDeserialize
{
    public int Priority => 0;
    
    public void Serialize(EcsWorld world, Stream stream)
    {
        foreach (var component in EcsComponentRegistry.GetComponents())
            MessagePackSerializer.Typeless.Serialize(stream, component);
    }

    public object Deserialize(EcsWorld world, object obj, object? jobMetaData)
    {
        if (obj is EcsComponentType type)
        {
            EcsComponentRegistry.TryRegisterComponentType(type);
            world.Registry.Register(type);
        }

        return jobMetaData;
    }
}