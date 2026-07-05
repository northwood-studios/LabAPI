using InventorySystem.Items.Pickups;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using BaseWaypointToy = AdminToys.WaypointToy;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.WaypointToyPickupAdded"/> event.
/// </summary>
public class WaypointToyPickupAddedEventArgs : EventArgs, IPickupEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WaypointToyPickupAddedEventArgs"/> class.
    /// </summary>
    /// <param name="waypointToy">The waypoint this pickup is added to.</param>
    /// <param name="pickupBase">The pickup item.</param>
    public WaypointToyPickupAddedEventArgs(BaseWaypointToy waypointToy, ItemPickupBase pickupBase)
    {
        Waypoint = WaypointToy.Get(waypointToy);
        Pickup = Pickup.Get(pickupBase);
    }

    /// <inheritdoc />
    public Pickup Pickup { get; }

    /// <summary>
    /// Gets the waypoint associated with the action.
    /// </summary>
    public WaypointToy Waypoint { get; }
}
