using Meatcorps.Engine.Core.Data;

namespace Meatcorps.Engine.Ecs.Components;

public struct EcsPrefabComponent
{
    public string Name;
    public int Id;
    public string Group;
    public RectF Icon;

    public EcsPrefabComponent(string name, RectF icon, string group = "Default", int id = 0)
    {
        Name = name;
        Id = id;
        Group = group;
        Icon = icon;
    }
}