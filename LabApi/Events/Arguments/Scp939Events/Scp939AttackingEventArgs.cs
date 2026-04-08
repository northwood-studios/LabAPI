using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp939Events;

/// <summary>
/// Represents the event arguments for when SCP-939 is attacking a player.
/// </summary>
public class Scp939AttackingEventArgs : EventArgs, IPlayerEvent, ITargetEvent, IAttackerPlayerEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp939AttackingEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-939 player instance.</param>
    /// <param name="target">The destructible that is being attacked.</param>
    /// <param name="damage">The damage dealt.</param>
    public Scp939AttackingEventArgs(ReferenceHub hub, ReferenceHub target, float damage)
    {
        IsAllowed = true;
        Player = Player.Get(hub);
        Target = Player.Get(target);
        Damage = damage;
    }

    /// <summary>
    /// The destructible that is being attacked.
    /// </summary>
    public Player Target { get; set; }

    /// <summary>
    /// The SCP-939 player instance.
    /// </summary>
    public Player Player { get; }

    /// <inheritdoc />
    public Player? Attacker => Player;

    /// <summary>
    /// The damage dealt.
    /// </summary>
    public float Damage { get; set; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}