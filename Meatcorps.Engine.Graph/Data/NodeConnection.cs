namespace Meatcorps.Engine.Graph.Data;

public readonly record struct NodeConnection(
    int SourceNodeId,
    int SourceOutputId,
    int TargetNodeId,
    int TargetInputId);