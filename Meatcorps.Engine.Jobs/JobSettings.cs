namespace Meatcorps.Engine.Jobs;

public class JobSettings
{
    public int MaxThreads { get; init; } = 10;
    public int InitialBufferSize { get; init; } = 1000;
    public int DefaultBatchSize { get; init; } = 100;

    public JobSettings()
    {
        MaxThreads = Environment.ProcessorCount;
        InitialBufferSize = 1000;
        DefaultBatchSize = 100;
    }

}