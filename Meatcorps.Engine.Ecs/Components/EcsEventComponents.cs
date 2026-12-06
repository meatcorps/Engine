namespace Meatcorps.Engine.Ecs.Components;

public struct EcsFireOnceEvent
{
    public EcsEntity TargetEntity;
    public EcsEntity SourceEntity;
}

public struct EcsAcknowledgeEvent
{
    public EcsEntity AcknowledgeId;
    public EcsEntity TargetEntity;
    public EcsEntity SourceEntity;
}