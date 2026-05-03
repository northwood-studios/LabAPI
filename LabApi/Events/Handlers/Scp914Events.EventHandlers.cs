using LabApi.Events.Arguments.Scp914Events;

namespace LabApi.Events.Handlers;

/// <summary>
/// Handles all events related to SCP-914.
/// </summary>
public static partial class Scp914Events
{
    /// <summary>
    /// Gets called when SCP-914 is being activated.
    /// </summary>
    public static LabEvent<Scp914ActivatingEventArgs> Activating = new();

    /// <summary>
    /// Gets called when SCP-914 is activated.
    /// </summary>
    public static LabEvent<Scp914ActivatedEventArgs> Activated = new();

    /// <summary>
    /// Gets called when SCP-914's knob is changing.
    /// </summary>
    public static LabEvent<Scp914KnobChangingEventArgs> KnobChanging = new();

    /// <summary>
    /// Gets called when SCP-914's knob has changed.
    /// </summary>
    public static LabEvent<Scp914KnobChangedEventArgs> KnobChanged = new();

    /// <summary>
    /// Gets called when SCP-914 is processing a pickup.
    /// </summary>
    public static LabEvent<Scp914ProcessingPickupEventArgs> ProcessingPickup = new();

    /// <summary>
    /// Gets called when SCP-914 has processed a pickup.
    /// </summary>
    public static LabEvent<Scp914ProcessedPickupEventArgs> ProcessedPickup = new();

    /// <summary>
    /// Gets called when SCP-914 is processing a player.
    /// </summary>
    public static LabEvent<Scp914ProcessingPlayerEventArgs> ProcessingPlayer = new();

    /// <summary>
    /// Gets called when SCP-914 has processed a player.
    /// </summary>
    public static LabEvent<Scp914ProcessedPlayerEventArgs> ProcessedPlayer = new();

    /// <summary>
    /// Gets called when SCP-914 is processing an inventory item.
    /// </summary>
    public static LabEvent<Scp914ProcessingInventoryItemEventArgs> ProcessingInventoryItem = new();

    /// <summary>
    /// Gets called when SCP-914 has processed an inventory item.
    /// </summary>
    public static LabEvent<Scp914ProcessedInventoryItemEventArgs> ProcessedInventoryItem = new();
}