using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using MapGeneration;
using PlayerRoles;
using System;
using System.Collections.Generic;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.ScanCountdownRestarted"/> event.
/// </summary>
public class Scp079ScanCountdownRestartedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079ScanCountdownRestartedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="teams">The teams to scan for.</param>
    /// <param name="zones">The zones to scan.</param>
    /// <param name="cooldown">The wait time in seconds before scanning begins.</param>
    public Scp079ScanCountdownRestartedEventArgs(ReferenceHub hub, IReadOnlyList<Team> teams, IReadOnlyList<FacilityZone> zones, float cooldown)
    {
        Player = Player.Get(hub);
        Teams = teams;
        Zones = zones;
        Cooldown = cooldown;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The teams to scan for.
    /// </summary>
    public IReadOnlyList<Team> Teams { get; }

    /// <summary>
    /// The zones to scan.
    /// </summary>
    public IReadOnlyList<FacilityZone> Zones { get; }

    /// <summary>
    /// The wait time in seconds before scanning begins.
    /// </summary>
    public float Cooldown { get; set; }
}
