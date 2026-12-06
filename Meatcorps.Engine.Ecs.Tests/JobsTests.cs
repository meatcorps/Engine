using System.Buffers;
using System.Collections.Concurrent;
using Meatcorps.Engine.Jobs;
using Meatcorps.Engine.Jobs.Data;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class JobsTests
{
    [TestMethod]
    public void JobForeach_Test()
    {
        using var scheduler = new JobScheduler();
        
        scheduler.Initialize();
        
        scheduler.ScheduleForEach((i, data) => Console.WriteLine($"{i}: {data.Start}-{data.Length} 10000"), 0, 10000, 1000);
        
        scheduler.Run();
    }

    [TestMethod]
    public void ThreadQueue_ShouldNotMissAnyJob2()
    {
        using var scheduler = new JobScheduler();

        var totalJobsDone = new ConcurrentBag<string>();
        
        var action = (int id, JobMetaData metaData) =>
        {
            //Console.WriteLine($"Job {id} completed Iteration: {metaData.Start} Job: {metaData.End}");
            totalJobsDone.Add($"Job {id} completed Iteration: {metaData.Start} Job: {metaData.Length}");
            _  = Math.Sqrt(id);
        };
            
        scheduler.Initialize();
        //var i = 1;
        for (int i = 0; i < 10; i++)
        {

            for (int j = 0; j < 10; j++)
            {
                scheduler.Schedule(action, new JobMetaData(i, j));
            }

            Should.CompleteIn(() =>
            {
                scheduler.Run();
            }, TimeSpan.FromSeconds(2));

        }
            
        scheduler.Dispose();
        
        totalJobsDone.Count.ShouldBe(100);
        return;
        var data = totalJobsDone.ToArray();
        data.Sort();

        foreach (var line in data)
        {
            Console.WriteLine(line);
        }
    }
    
    [TestMethod]
    public void ThreadQueue_ShouldNotHang()
    {
        using var scheduler = new JobScheduler();

        var totalJobsDone = new ConcurrentBag<string>();

        var action = (int id, JobMetaData metaData) =>
        {
            Thread.Sleep(2);
            totalJobsDone.Add($"Job {id} completed Iteration: {metaData.Start} Job: {metaData.Length}");
        };

        for (int x = 0; x < 10; x++) 
        {
            scheduler.Initialize();
        //var i = 1;
            for (int i = 0; i < 1000; i++)
            {

                for (int j = 0; j < 3; j++)
                {
                    scheduler.Schedule(action, new JobMetaData(i, j));
                }

                Should.CompleteIn(() => { scheduler.Run(); }, TimeSpan.FromSeconds(2));

            }
            scheduler.Dispose();
        }

        
        totalJobsDone.Count.ShouldBe(3000);
        return;
        var data = totalJobsDone.ToArray();
        data.Sort();

        foreach (var line in data)
        {
            Console.WriteLine(line);
        }
    }
    
    [TestMethod]
    public void ThreadQueue_WithNonBlockingJobShouldWork()
    {
        using var scheduler = new JobScheduler( new JobSettings
        {
            DefaultBatchSize = 1000,
            MaxThreads = 4,
        });
        scheduler.Initialize();
        
        var handle = scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(100); }, new JobMetaData(1));
        scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(500); }, new JobMetaData(2));
        scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(10); }, new JobMetaData(3));
        scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(10); }, new JobMetaData(4));
        scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(500); }, new JobMetaData(5));
        scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(10); }, new JobMetaData(6));
        scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(10); }, new JobMetaData(7));
        
        scheduler.JobDone(handle).ShouldBeFalse();
        var handle2 = new JobHandle();
        var count = 0;
        var done = false;
        while (!scheduler.RunNonBlocking())
        {
            count++;

            if (count == 10)
            {
                handle2 = scheduler.Schedule((int id, JobMetaData metaData) => { Thread.Sleep(100); },
                    new JobMetaData(8));
            }

            foreach (var jobState in scheduler.CurrentQueue.AllIncludingDone())
            {
                //Console.Write("W:" + jobState.Item2.Worker + " (J:" + jobState.Item2.Id + ") " + jobState.Item2.State + " | ");
                if (jobState.Item2.Id == 1)
                {
                    scheduler.JobDone(handle).ShouldBe(jobState.Item2.State == JobState.Completed);
                }
            }
            scheduler.DebugWorkers();
            //Console.Write("   > Job 1 is done? " + scheduler.JobDone(handle));
            //Console.WriteLine();
            Thread.Sleep(10);
        }
        
        
        scheduler.JobDone(handle).ShouldBeTrue();
        scheduler.JobDone(handle2).ShouldBeTrue();
    }

    [TestMethod]
    public void Foreach_Test()
    {

        using var scheduler = new JobScheduler();
        var array = ArrayPool<int>.Shared.Rent(1000000);
        scheduler.ScheduleForEach((i, data) =>
        {
            array.AsSpan(data.Start, data.Length).Sort();
        }, 0, 1000000, 10000);
        
        scheduler.Run();
        ArrayPool<int>.Shared.Return(array);
    }
    
    private struct VerySimpleJob: IJob
    {
        public int Value;

        public void Run(int runnerId)
        {
            Console.WriteLine($"Worker {runnerId} got {Value}");
            Thread.Sleep(100);
        }
    }
}

