using LabApi.Events.Arguments.Scp173Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all the events related to SCP-173.
/// </summary>
public static partial class Scp173Events
{
    /// <summary>
    /// Gets called when the breakneck speed of SCP-173 is changing.
    /// </summary>
    public static LabEvent<Scp173BreakneckSpeedChangingEventArgs> BreakneckSpeedChanging = new();

    /// <summary>
    /// Gets called when the breakneck speed of SCP-173 has changed.
    /// </summary>
    public static LabEvent<Scp173BreakneckSpeedChangedEventArgs> BreakneckSpeedChanged = new();

    /// <summary>
    /// Gets called when a new observer is being added to SCP-173.
    /// </summary>
    public static LabEvent<Scp173AddingObserverEventArgs> AddingObserver = new();

    /// <summary>
    /// Gets called when a new observer has been added to SCP-173.
    /// </summary>
    public static LabEvent<Scp173AddedObserverEventArgs> AddedObserver = new();

    /// <summary>
    /// Gets called when an observer is being removed from SCP-173.
    /// </summary>
    public static LabEvent<Scp173RemovingObserverEventArgs> RemovingObserver = new();

    /// <summary>
    /// Gets called when an observer has been removed from SCP-173.
    /// </summary>
    public static LabEvent<Scp173RemovedObserverEventArgs> RemovedObserver = new();

    /// <summary>
    /// Gets called when SCP-173 is creating a tantrum.
    /// </summary>
    public static LabEvent<Scp173CreatingTantrumEventArgs> CreatingTantrum = new();

    /// <summary>
    /// Gets called when SCP-173 has created a tantrum.
    /// </summary>
    public static LabEvent<Scp173CreatedTantrumEventArgs> CreatedTantrum = new();

    /// <summary>
    /// Gets called when SCP-173 is playing a sound.
    /// </summary>
    public static LabEvent<Scp173PlayingSoundEventArgs> PlayingSound = new();

    /// <summary>
    /// Gets called when SCP-173 has played a sound.
    /// </summary>
    public static LabEvent<Scp173PlayedSoundEventArgs> PlayedSound = new();

    /// <summary>
    /// Gets called when SCP-173 is teleporting.
    /// </summary>
    public static LabEvent<Scp173TeleportingEventArgs> Teleporting = new();

    /// <summary>
    /// Gets called when SCP-173 has teleported.
    /// </summary>
    public static LabEvent<Scp173TeleportedEventArgs> Teleported = new();

    /// <summary>
    /// Gets called when SCP-173 is attempting to snap a target.
    /// </summary>
    public static LabEvent<Scp173SnappingEventArgs> Snapping = new();

    /// <summary>
    /// Gets called when SCP-173 has snapped a target.
    /// </summary>
    public static LabEvent<Scp173SnappedEventArgs> Snapped = new();
}