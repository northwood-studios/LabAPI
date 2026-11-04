using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using AttackType = PlayerStatsSystem.Scp096DamageHandler.AttackType;

namespace LabApi.Events.Arguments.Scp096Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp096Events.AttackingPlayer"/> event.
/// </summary>
public class Scp096AttackingPlayerEventArgs : EventArgs, IPlayerEvent, ITargetEvent, ICancellableEvent, IAttackerPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp096AttackingPlayerEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-096 player instance.</param>
    /// <param name="target">The player that is being attacked.</param>
    /// <param name="isTracked">Whether the <paramref name="target"/> is already being tracked by SCP-096.</param>
    /// <param name="attackType">The type of attack being performed.</param>
    public Scp096AttackingPlayerEventArgs(ReferenceHub hub, ReferenceHub target, bool isTracked, AttackType attackType)
    {
        Player = Player.Get(hub);
        Target = Player.Get(target);
        IsTracked = isTracked;
        AttackType = attackType;
        IsAllowed = true;
    }

    /// <summary>
    /// Gets the SCP-096 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the player that is being attacked.
    /// </summary>
    public Player Target { get; }

    /// <summary>
    /// Gets whether the <see cref="Target"/> is already being tracked by SCP-096.
    /// </summary>
    public bool IsTracked { get; set; }

    /// <summary>
    /// Gets the type of attack being performed.
    /// </summary>
    public AttackType AttackType { get; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }

    /// <inheritdoc />
    public Player Attacker => Player;
}
