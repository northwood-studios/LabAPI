using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using MapGeneration;
using PlayerRoles;
using System;
using System.Collections.Generic;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.ScanSuccessful"/> event.
/// </summary>
public class Scp079ScanSuccessfulEventArgs : EventArgs, IPlayerEvent, ITargetEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079ScanSuccessfulEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="teams">The teams scanned for.</param>
    /// <param name="zones">The zones scanned.</param>
    /// <param name="target">The player that was detected.</param>
    public Scp079ScanSuccessfulEventArgs(ReferenceHub hub, IReadOnlyList<Team> teams, IReadOnlyList<FacilityZone> zones, ReferenceHub target)
    {
        Player = Player.Get(hub);
        Teams = teams;
        Zones = zones;
        Target = Player.Get(target);
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The teams scanned for.
    /// </summary>
    public IReadOnlyList<Team> Teams { get; }

    /// <summary>
    /// The zones scanned.
    /// </summary>
    public IReadOnlyList<FacilityZone> Zones { get; }

    /// <summary>
    /// The player that was detected.
    /// </summary>
    public Player Target { get; }
}
