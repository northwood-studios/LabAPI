using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using PlayerRoles;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.ScanTeamSelected"/> event.
/// </summary>
public class Scp079ScanTeamSelectedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079ScanTeamSelectedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="team">The selected/deselected team.</param>
    /// <param name="active">Whether the team is active.</param>
    public Scp079ScanTeamSelectedEventArgs(ReferenceHub hub, Team team, bool active)
    {
        Player = Player.Get(hub);
        Team = team;
        Active = active;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The selected/deselected team.
    /// </summary>
    public Team Team { get; }

    /// <summary>
    /// Whether the team is active.
    /// </summary>
    public bool Active { get; }
}
