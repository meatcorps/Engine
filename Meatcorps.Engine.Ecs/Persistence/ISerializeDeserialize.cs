using Meatcorps.Engine.Ecs.Services;

namespace Meatcorps.Engine.Ecs.Persistence;

public interface ISerializeDeserialize
{
    public int Priority { get; }
    void Serialize(EcsWorld world, Stream stream);
    object Deserialize(EcsWorld world, object obj, object? jobMetaData);
}