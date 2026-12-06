using Meatcorps.Engine.Ecs.Data;
using Shouldly;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class BitFilterTest
{
    private ulong[] _bitFilterArray = new ulong[1000000];

    [TestInitialize]
    public void Setup()
    {
        _bitFilterArray = new ulong[1000000];
        
        _bitFilterArray[0] = 1;
        _bitFilterArray[1] = 1 << 2;
    }
    
    [TestMethod]
    public void Test_BitFilter()
    {
        var counter = 0;
        ulong match = 1L;
        for (var i = 0; i < _bitFilterArray.Length; i++)
        {
            var result = _bitFilterArray[i] & match;
            counter += result != 0 ? 1 : 0;
        }
        
        counter.ShouldBe(1);
    }
    
    [TestMethod]
    public void Test_BitFilter2()
    {
        var counter = 0;
        ulong match = 1L;
        for (var i = 0; i < _bitFilterArray.Length; i++)
        {
            var result = _bitFilterArray[i] & match;
            if (result != 0)
                counter++;
        }
        
        counter.ShouldBe(1);
    }

    [TestMethod]
    public void SparseSet_Test()
    {
        using var sparseSet = new ComponentSparseSet<TestStruct>(10, new EcsComponentType());
        sparseSet.Add(2, new TestStruct("Test1"));
        sparseSet.Add(5, new TestStruct("Test2"));
        sparseSet.Add(6, new TestStruct("Test3"));
        sparseSet.Add(8, new TestStruct("Test4"));
        sparseSet.Remove(5);
        
        Console.WriteLine(sparseSet.DebugString());
        sparseSet.DenseSetCount.ShouldBe(3);
    }
    
}

public struct TestStruct
{
    public string Name;
    
    public TestStruct(string name)
    {
        Name = name;
    }
    
    public override string ToString() => Name;
}