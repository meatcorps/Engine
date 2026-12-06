using System.Numerics;

namespace Meatcorps.Engine.Ecs.Tests;

[TestClass]
public class SpatialGridTests
{
    [TestMethod]
    public void Test_SpatialGrid()
    {
        Console.WriteLine((new Vector2(-1000, -1000)).GetHashCode());
        Console.WriteLine((new Vector2(1000, -1000)).GetHashCode());
        Console.WriteLine((new Vector2(-1000, 1000)).GetHashCode());
        Console.WriteLine((new Vector2(1000, 1000)).GetHashCode());
        var arr = new int[] {10, 10, 100, 100, 400, 400, 800, 800};
        
        
        
        var result = arr.AsSpan().BinarySearch(800);
        
        Console.WriteLine(result);
    }
}