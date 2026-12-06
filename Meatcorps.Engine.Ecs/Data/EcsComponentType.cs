namespace Meatcorps.Engine.Ecs.Data;

public struct EcsComponentType: IComparable<EcsComponentType>
{
    public Type Type;
    public int Index;

    public int CompareTo(EcsComponentType other)
    {
        return Index.CompareTo(other.Index);
    }
    
    public override int GetHashCode() => Index;

    public override string ToString()
    {
        return $"({Index}) {Type.Name}";
    }
}