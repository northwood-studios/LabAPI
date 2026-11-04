using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using AttackType = PlayerStatsSystem.Scp096DamageHandler.AttackType;

namespace LabApi.Events.Arguments.Scp096Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp096Events.AttackedPlayer"/> event.
/// </summary>
public class Scp096AttackedPlayerEventArgs : EventArgs, IPlayerEvent, ITargetEvent, IAttackerPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp096AttackedPlayerEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-096 player instance.</param>
    /// <param name="target">The player that is being attacked.</param>
    /// <param name="isTracked">Whether the <paramref name="target"/> was already being tracked by SCP-096 before damage was dealt.</param>
    /// <param name="attackType">The type of attack that was performed.</param>
    public Scp096AttackedPlayerEventArgs(ReferenceHub hub, ReferenceHub target, bool isTracked, AttackType attackType)
    {
        Player = Player.Get(hub);
        Target = Player.Get(target);
        IsTracked = isTracked;
        AttackType = attackType;
    }

    /// <summary>
    /// Gets the SCP-096 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the player that was attacked.
    /// </summary>
    public Player Target { get; }

    /// <summary>
    /// Gets whether the <see cref="Target"/> was already being tracked by SCP-096 before damage was dealt.
    /// </summary>
    public bool IsTracked { get; }

    /// <summary>
    /// Gets the type of attack that was performed.
    /// </summary>
    public AttackType AttackType { get; }

    /// <inheritdoc />
    public Player Attacker => Player;
}
