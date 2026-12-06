namespace Meatcorps.Engine.Jobs.Data;

public struct JobMetaData
{
    public int Id { get; init; }
    public int Start { get; init; }
    public int Length { get; init; }
    public int Group { get; init; } 
    public int Worker { get; set; }
    public JobState State { get; set; }

    public JobMetaData(int start, int length)
    {
        Start = start;
        Length = length;
    }
    
    public JobMetaData(int id, int start, int length)
    {
        Id = id;
        Start = start;
        Length = length;
    }

    public JobMetaData(int id)
    {
        Id = id;
    }
}

public enum JobState
{
    Queued,
    Running,
    Completed,
}

public struct JobHandle
{
    public int Id { get; init; }
    public int RunId { get; init; }
    public int Group { get; init; }
}