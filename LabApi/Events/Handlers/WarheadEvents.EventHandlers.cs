using LabApi.Events.Arguments.WarheadEvents;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all the events related to the warhead.
/// </summary>
public static partial class WarheadEvents
{
    /// <summary>
    /// Gets called when the warhead countdown is starting.
    /// </summary>
    public static LabEvent<WarheadStartingEventArgs> Starting = new();

    /// <summary>
    /// Gets called when the warhead countdown has started.
    /// </summary>
    public static LabEvent<WarheadStartedEventArgs> Started = new();

    /// <summary>
    /// Gets called when the warhead countdown is stopping.
    /// </summary>
    public static LabEvent<WarheadStoppingEventArgs> Stopping = new();

    /// <summary>
    /// Gets called when the warhead countdown has stopped.
    /// </summary>
    public static LabEvent<WarheadStoppedEventArgs> Stopped = new();

    /// <summary>
    /// Gets called when the warhead is being detonated.
    /// </summary>
    public static LabEvent<WarheadDetonatingEventArgs> Detonating = new();

    /// <summary>
    /// Gets called when the warhead has been detonated.
    /// </summary>
    public static LabEvent<WarheadDetonatedEventArgs> Detonated = new();
}