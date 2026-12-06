using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Services;
using MessagePack;

namespace Meatcorps.Engine.Ecs.Persistence.Serializers;

public class RelationSerializer: ISerializeDeserialize
{
    public int Priority => 2;
    
    public void Serialize(EcsWorld world, Stream stream)
    {
        foreach (var group in world.Relations.RelationDataSet.AllGroups())
        foreach (var relation in world.Relations.RelationDataSet[group])
        {
            if (!world.CanBeSerialized(relation.Entity1) || !world.CanBeSerialized(relation.Entity2))
                continue;
            
            var type = EcsComponentRegistry.GetComponentUnsafe(relation.Group);
            var dto = new RelationPairDto {Entity1 = relation.Entity1, Entity2 = relation.Entity2, Type = type.Type};
            MessagePackSerializer.Typeless.Serialize(stream, dto);
        }
    }

    public object Deserialize(EcsWorld world, object obj, object? jobMetaData)
    {
        if (obj is RelationPairDto dto)
        {
            var type = EcsComponentRegistry.GetComponentUnsafe(dto.Type);
            world.Relations.RelationDataSet.Add(new RelationPair(type.Index, dto.Entity1, dto.Entity2, false));
        }

        return jobMetaData;
    }
}

public struct RelationPairDto
{
    public Type Type;
    public int Entity1;
    public int Entity2;
}