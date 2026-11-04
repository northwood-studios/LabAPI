using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using MapGeneration;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.ScanZoneSelected"/> event.
/// </summary>
public class Scp079ScanZoneSelectedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079ScanZoneSelectedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="zone">The selected/deselected zone.</param>
    /// <param name="active">Whether the zone is active.</param>
    public Scp079ScanZoneSelectedEventArgs(ReferenceHub hub, FacilityZone zone, bool active)
    {
        Player = Player.Get(hub);
        Zone = zone;
        Active = active;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The selected/deselected zone.
    /// </summary>
    public FacilityZone Zone { get; }

    /// <summary>
    /// Whether the zone is active.
    /// </summary>
    public bool Active { get; }
}
