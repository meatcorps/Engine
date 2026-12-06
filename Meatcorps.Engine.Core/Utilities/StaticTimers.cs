using Meatcorps.Engine.Core.Extensions;

namespace Meatcorps.Engine.Core.Utilities;

/// <summary>
/// Provides stateless helper methods for common timer and time-based value calculations.
/// </summary>
/// <remarks>
/// Use this utility class for update-loop timer checks, normalized timer progress,
/// discrete timer step calculation, and frame-rate-independent smoothing toward a target value.
/// The class does not store global timer state; callers provide and maintain elapsed time,
/// next trigger time, or smoothed values through method parameters.
/// </remarks>
public static class StaticTimers
{
    /// <summary>
    /// Advances an elapsed timer by the specified delta time and reports whether the fixed interval has been reached.
    /// </summary>
    /// <param name="elapsed">The accumulated elapsed time in seconds. This value is increased by <paramref name="deltaTime" /> and reset to zero when the interval is reached.</param>
    /// <param name="intervalInSeconds">The interval duration in seconds required to trigger the timer.</param>
    /// <param name="deltaTime">The time in seconds to add to the elapsed timer.</param>
    /// <returns><see langword="true" /> if the accumulated elapsed time reaches or exceeds the interval; otherwise, <see langword="false" />.</returns>
    public static bool FixedTimer(ref float elapsed, float intervalInSeconds, float deltaTime)
    {
        elapsed += deltaTime;
        if (elapsed < intervalInSeconds)
            return false;
        elapsed = 0;
        return true;
    }

    /// <summary>
    /// Checks whether the current time has reached the next fixed trigger time, initializing or advancing the trigger time as needed.
    /// </summary>
    /// <param name="now">The current time in seconds used to evaluate the timer.</param>
    /// <param name="nextTime">The scheduled time in seconds for the next trigger. If this value is less than or equal to zero, it is initialized to <paramref name="now" /> plus <paramref name="intervalInSeconds" />. When the timer triggers, it is advanced by <paramref name="intervalInSeconds" />.</param>
    /// <param name="intervalInSeconds">The fixed interval in seconds between timer triggers.</param>
    /// <returns><see langword="true" /> if <paramref name="now" /> has reached or exceeded <paramref name="nextTime" />; otherwise, <see langword="false" />.</returns>
    public static bool StrictFixedTimerFloat(ref float now, ref float nextTime, float intervalInSeconds)
    {
        if (nextTime <= 0.0f)
            nextTime = now + intervalInSeconds;

        if (nextTime <= now)
        {
            nextTime += intervalInSeconds;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the current time has reached the next scheduled trigger time, preserving a fixed interval schedule.
    /// </summary>
    /// <param name="now">The current time in seconds used to compare against the next scheduled trigger time.</param>
    /// <param name="nextTime">The next scheduled trigger time in seconds. If this value is less than or equal to zero, it is initialized from <paramref name="now" /> and <paramref name="intervalInSeconds" />; when triggered, it is advanced by one interval.</param>
    /// <param name="intervalInSeconds">The fixed interval duration in seconds between trigger times.</param>
    /// <returns><see langword="true" /> if <paramref name="now" /> has reached or passed <paramref name="nextTime" />; otherwise, <see langword="false" />.</returns>
    public static bool StrictFixedTimer(ref float now, ref double nextTime, double intervalInSeconds)
    {
        if (nextTime <= 0.0)
            nextTime = now + intervalInSeconds;

        if (nextTime <= now)
        {
            nextTime += intervalInSeconds;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Advances a timer by the specified delta time and reports whether the total duration has been reached.
    /// </summary>
    /// <param name="elapsed">The accumulated elapsed time in seconds. This value is increased by <paramref name="deltaTime" /> and clamped to <paramref name="totalInSeconds" /> when the total duration is reached.</param>
    /// <param name="totalInSeconds">The total duration in seconds required for the timer to complete.</param>
    /// <param name="deltaTime">The time in seconds to add to the elapsed timer.</param>
    /// <returns><see langword="true" /> if the accumulated elapsed time reaches or exceeds the total duration; otherwise, <see langword="false" />.</returns>
    public static bool TimerOn(ref float elapsed, float totalInSeconds, float deltaTime)
    {
        elapsed += deltaTime;

        if (elapsed >= totalInSeconds)
        {
            elapsed = totalInSeconds;
            return true;
        }

        return false;
    }

    /// <summary>
    /// Calculates the normalized progress of a timer from elapsed time and total duration.
    /// </summary>
    /// <param name="elapsed">The elapsed time in seconds.</param>
    /// <param name="total">The total duration in seconds used to normalize the elapsed time.</param>
    /// <returns>The timer progress clamped between 0 and 1.</returns>
    public static float TimerNormal(float elapsed, float total)
    {
        return Math.Clamp((elapsed + float.Epsilon) / total, 0, 1);
    }

    /// <summary>
    /// Calculates the discrete step index for a timer based on elapsed time, total duration, and maximum step count.
    /// </summary>
    /// <param name="elapsed">The elapsed time in seconds.</param>
    /// <param name="total">The total duration in seconds used to normalize the elapsed time.</param>
    /// <param name="maxSteps">The number of discrete timer steps.</param>
    /// <returns>The zero-based step index clamped between 0 and one less than <paramref name="maxSteps" />.</returns>
    public static int TimerStepValue(float elapsed, float total, int maxSteps)
    {
        return Math.Clamp((int)(TimerNormal(elapsed, total) * maxSteps), 0, maxSteps - 1);
    }

    /// <summary>
    /// Converts a normalized progress value into a zero-based discrete step index.
    /// </summary>
    /// <param name="normal">The normalized progress value to convert, typically in the range from 0 to 1.</param>
    /// <param name="maxSteps">The number of available steps. Must be greater than zero.</param>
    /// <returns>The clamped step index in the range from 0 to <paramref name="maxSteps" /> minus 1.</returns>
    public static int TimerStepNormalValue(float normal, int maxSteps)
    {
        return Math.Clamp((int)(normal * maxSteps), 0, maxSteps - 1);
    }

    /// <summary>
    /// Moves the specified value toward the destination value at the given speed using the supplied delta time, clamping to the destination when it would be crossed.
    /// </summary>
    /// <param name="value">The current value to update. This value is modified toward <paramref name="destinyValue" /> and set to the destination if the movement overshoots it.</param>
    /// <param name="destinyValue">The target value to move toward.</param>
    /// <param name="speed">The movement speed applied per second.</param>
    /// <param name="deltaTime">The elapsed time in seconds used to scale the movement.</param>
    /// <returns>The updated value after applying the movement.</returns>
    public static float SmoothValue(ref float value, float destinyValue, float speed, float deltaTime)
    {
        var diff = Math.Sign(destinyValue - value);
        var change = diff * speed * deltaTime;
        value += change;
        
        float newDiff = Math.Sign(destinyValue - value);
        if (!newDiff.EqualsSafe(diff))
            value = destinyValue;
            
        return value;
    }
}