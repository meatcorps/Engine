namespace Meatcorps.Engine.Ecs.Query;

public interface IEntityProvider
{
    ReadOnlySpan<int> GetEntities(ReadOnlySpan<int> span = default);
    (int[], int) GetEntitiesAsArray((int[], int) arrayAndLength);
    void OnQueryExecuted();
}