using Meatcorps.Engine.Core.Interfaces.Time;

namespace Meatcorps.Engine.LifeCycle.Tools;

public class TimeService : ITimeService
{
    private readonly ITimeProvider _timeProvider;
    private readonly double _startTime;

    private float _accumulator;
    private double _lastTime;

    public int MaxCatchUpCycles { get; set; } = 4;
    public float FixedUpdateRate { get; set; } = 60f;

    public float DeltaMultiplier { get; set; } = 1f;
    public float DeltaTime { get; private set; }
    public float FixedDeltaTime { get; private set; }
    public double TotalTime { get; private set; }
    public float Alpha { get; private set; }
    public int StepsThisFrame { get; private set; }
    public bool HitCatchUpCapThisFrame { get; private set; }

    public TimeService(ITimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        _startTime = _timeProvider.NowInSeconds();
        _lastTime = _startTime;
    }
    
    public void UpdateFrameTimes()
    {
        var now = _timeProvider.NowInSeconds();
        var frameDeltaTime = (float)(now - _lastTime);
        _lastTime = now;

        // Clamp giant hitches (window drag, breakpoints)
        if (frameDeltaTime > 0.25f) frameDeltaTime = 0.25f;

        DeltaTime = frameDeltaTime * DeltaMultiplier; // for interpolation/visuals
        FixedDeltaTime = 1f / FixedUpdateRate; // allow runtime change if needed
        _accumulator += frameDeltaTime * DeltaMultiplier;;

        StepsThisFrame = 0;
        HitCatchUpCapThisFrame = false;

        TotalTime = now - _startTime;
    }

    // Returns true while there is another fixed step to simulate this frame.
    public bool TryDequeueStep(out float fixedDeltaTime)
    {
        if (StepsThisFrame >= MaxCatchUpCycles && _accumulator >= FixedDeltaTime)
        {
            // We *would* keep simulating, but we’re at the cap.
            // Drop the remainder to keep the game responsive.
            _accumulator = 0f;
            HitCatchUpCapThisFrame = true;
        }

        if (_accumulator >= FixedDeltaTime && StepsThisFrame < MaxCatchUpCycles)
        {
            _accumulator -= FixedDeltaTime;
            StepsThisFrame++;
            fixedDeltaTime = FixedDeltaTime;
            return true;
        }

        fixedDeltaTime = 0f;
        return false;
    }

    public void FinalizeFrame()
    {
        // After all logic steps, compute interpolation for smooth rendering
        var lengthOfOneFixedStep = FixedDeltaTime <= 0f ? 1f : FixedDeltaTime;
        var interpolationRatio = _accumulator / lengthOfOneFixedStep;
        Alpha = interpolationRatio < 0f ? 0f : interpolationRatio > 1f ? 1f : interpolationRatio;
    }
}