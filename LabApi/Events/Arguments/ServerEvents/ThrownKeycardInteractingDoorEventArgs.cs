using Interactables.Interobjects.DoorUtils;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using KeycardPickupBase = InventorySystem.Items.Keycards.KeycardPickup;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.ThrownKeycardInteractingDoor"/> event.
/// </summary>
public class ThrownKeycardInteractingDoorEventArgs : EventArgs, IDoorEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ThrownKeycardInteractingDoorEventArgs"/> class.
    /// </summary>
    /// <param name="doorVariant">The door that keycard interacted with.</param>
    /// <param name="keycardPickupBase">The keycard that thrown.</param>
    /// <param name="canOpen">Whenever keycard can open the door.</param>
    public ThrownKeycardInteractingDoorEventArgs(DoorVariant doorVariant, KeycardPickupBase keycardPickupBase, bool canOpen)
    {
        IsAllowed = true;
        Door = Door.Get(doorVariant);
        Keycard = KeycardPickup.Get(keycardPickupBase);
        CanOpen = canOpen;
    }

    /// <inheritdoc />
    public Door Door { get; }

    /// <summary>
    /// Gets the thrown keycard.
    /// </summary>
    public KeycardPickup Keycard { get; }

    /// <summary>
    /// Gets whether keycard can open the door.
    /// </summary>
    public bool CanOpen { get; set; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
