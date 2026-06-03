using Interactables.Interobjects.DoorUtils;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using KeycardPickupBase = InventorySystem.Items.Keycards.KeycardPickup;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.ThrownKeycardInteractedDoor"/> event.
/// </summary>
public class ThrownKeycardInteractedDoorEventArgs : EventArgs, IDoorEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ThrownKeycardInteractingDoorEventArgs"/> class.
    /// </summary>
    /// <param name="doorVariant">The door that keycard interacted with.</param>
    /// <param name="keycardPickupBase">The keycard that thrown.</param>
    public ThrownKeycardInteractedDoorEventArgs(DoorVariant doorVariant, KeycardPickupBase keycardPickupBase)
    {
        Door = Door.Get(doorVariant);
        Keycard = KeycardPickup.Get(keycardPickupBase);
    }

    /// <inheritdoc />
    public Door Door { get; }

    /// <summary>
    /// Gets the thrown keycard.
    /// </summary>
    public KeycardPickup Keycard { get; }
}
