using Meatcorps.Engine.Core.Interfaces.Time;
using Raylib_cs;

namespace Meatcorps.Engine.RayLib.Providers;

public class RaylibTimeProvider: ITimeProvider
{
    public double NowInSeconds()
    {
        return Raylib.GetTime();
    }
}