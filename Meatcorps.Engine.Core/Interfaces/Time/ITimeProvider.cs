namespace Meatcorps.Engine.Core.Interfaces.Time;

/// <summary>
/// Provides the current time as a numeric value.
/// </summary>
/// <remarks>
/// Implementations define the time source and the unit of measurement used by returned values.
/// </remarks>
public interface ITimeProvider
{
    /// <summary>
    /// Gets the current time since the start of the application.
    /// </summary>
    /// <return>
    /// The current time as a numeric value, using the unit of measurement defined by the implementation.
    /// </return>
    double NowInSeconds();
}