using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using BaseWaypointToy = AdminToys.WaypointToy;

namespace LabApi.Events.Arguments.ServerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.ServerEvents.WaypointToyPickupRemoved"/> event.
/// </summary>
public class WaypointToyPlayerRemovedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WaypointToyPlayerRemovedEventArgs"/> class.
    /// </summary>
    /// <param name="waypointToy">The waypoint this player is removed from.</param>
    /// <param name="hub">The player.</param>
    public WaypointToyPlayerRemovedEventArgs(BaseWaypointToy waypointToy, ReferenceHub hub)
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
