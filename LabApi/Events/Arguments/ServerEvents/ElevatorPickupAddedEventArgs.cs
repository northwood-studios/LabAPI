using Interactables.Interobjects;
using InventorySystem.Items.Pickups;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.ElevatorPickupAdded"/> event.
/// </summary>
public class ElevatorPickupAddedEventArgs : EventArgs, IPickupEvent, IElevatorEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ElevatorPickupAddedEventArgs"/> class.
    /// </summary>
    /// <param name="chamber">The elevator this pickup is added to.</param>
    /// <param name="pickupBase">The pickup item.</param>
    public ElevatorPickupAddedEventArgs(ElevatorChamber chamber, ItemPickupBase pickupBase)
    {
        Elevator = Elevator.Get(chamber);
        Pickup = Pickup.Get(pickupBase);
    }

    /// <inheritdoc />
    public Pickup Pickup { get; }

    /// <inheritdoc />
    public Elevator Elevator { get; }
}
