namespace Meatcorps.Engine.Ecs.Components;

public struct EcsTreeComponent
{
    public int Parent;
    public int PreviousSibling;
    public int NextSibling;
    public int FirstChild;
    public int LastChild;
}