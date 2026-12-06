using Meatcorps.Engine.Ecs.Extensions;
using Meatcorps.Engine.Ecs.Services;
using Meatcorps.Engine.Jobs;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class EcsParallelQueryTest
{
    [TestMethod]
    public void Test_ParallelQuery()
    {
        using var scheduler = new JobScheduler(new JobSettings
        {
            DefaultBatchSize = 1000,
            MaxThreads = 16,
            InitialBufferSize = 1000
        });
        scheduler.Initialize();

        using var world = EcsWorld.CreateOrGet(1);
        world.JobScheduler = scheduler;

        var n = 10_000;
        
        for (int i = 0; i < n; i++)
            world.CreateEntity(new UnitTestComponent1(), new UnitTestComponent2(), new UnitTestComponent3());

        var total = 0;
        object locker = new object();
        world.CreateQuery<UnitTestComponent1, UnitTestComponent2, UnitTestComponent3>()
            .ParallelQuery((ref entity1, ref item1, ref item2, ref item3) =>
            {
                lock (locker)
                {
                    total++;
                }
            }, 1000);
        
        scheduler.Run();
        
        total.ShouldBe(n);
    }
}