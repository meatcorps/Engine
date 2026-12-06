namespace Meatcorps.Engine.Jobs.Data;

public interface IJob
{
    void Run(int runnerId);
}