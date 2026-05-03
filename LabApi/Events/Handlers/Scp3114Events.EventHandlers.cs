using LabApi.Events.Arguments.Scp3114Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all events related to SCP-3114.
/// </summary>
public static partial class Scp3114Events
{
    /// <summary>
    /// Gets called when SCP-3114 is disguising itself.
    /// </summary>
    public static LabEvent<Scp3114DisguisingEventArgs> Disguising = new();

    /// <summary>
    /// Gets called when SCP-3114 has disguised itself.
    /// </summary>
    public static LabEvent<Scp3114DisguisedEventArgs> Disguised = new();

    /// <summary>
    /// Gets called when SCP-3114 is revealing itself.
    /// </summary>
    public static LabEvent<Scp3114RevealingEventArgs> Revealing = new();

    /// <summary>
    /// Gets called when SCP-3114 has revealed itself.
    /// </summary>
    public static LabEvent<Scp3114RevealedEventArgs> Revealed = new();

    /// <summary>
    /// Gets called when SCP-3114 is starting to strangle a player.
    /// </summary>
    public static LabEvent<Scp3114StrangleStartingEventArgs> StrangleStarting = new();

    /// <summary>
    /// Gets called when SCP-3114 has started to strangle a player.
    /// </summary>
    public static LabEvent<Scp3114StrangleStartedEventArgs> StrangleStarted = new();

    /// <summary>
    /// Gets called when SCP-3114 is aborting their strangle on the player.
    /// </summary>
    public static LabEvent<Scp3114StrangleAbortingEventArgs> StrangleAborting = new();

    /// <summary>
    /// Gets called when SCP-3114 started dancing.
    /// </summary>
    public static LabEvent<Scp3114StartedDanceEventArgs> Dance = new();

    /// <summary>
    /// Gets called when SCP-3114 is about to dance.
    /// </summary>
    public static LabEvent<Scp3114StartingDanceEventArgs> StartDancing = new();

    /// <summary>
    /// Gets called when SCP-3114 has aborted their strangle on the player.
    /// </summary>
    public static LabEvent<Scp3114StrangleAbortedEventArgs> StrangleAborted = new();
}