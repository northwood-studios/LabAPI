using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using BaseWaypointToy = AdminToys.WaypointToy;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.WaypointToyPickupAdded"/> event.
/// </summary>
public class WaypointToyPlayerAddedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WaypointToyPlayerAddedEventArgs"/> class.
    /// </summary>
    /// <param name="waypointToy">The waypoint this player is added to.</param>
    /// <param name="hub">The player.</param>
    public WaypointToyPlayerAddedEventArgs(BaseWaypointToy waypointToy, ReferenceHub hub)
    {
        Waypoint = WaypointToy.Get(waypointToy);
        Player = Player.Get(hub);
    }

    /// <inheritdoc />
    public Player Player { get; }

    /// <summary>
    /// Gets the waypoint associated with the action.
    /// </summary>
    public WaypointToy Waypoint { get; }
}
