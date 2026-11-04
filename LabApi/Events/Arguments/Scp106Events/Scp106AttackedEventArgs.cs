using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp106Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp106Events.Attacked"/> event.
/// </summary>
public class Scp106AttackedEventArgs : EventArgs, IPlayerEvent, ITargetEvent, IAttackerPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp106AttackedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-106 player instance.</param>
    /// <param name="target">The player that is being attacked.</param>
    /// <param name="isTraumatized">Whether the <paramref name="target"/> should be killed instantly.</param>
    /// <param name="isCorroding">Whether the <paramref name="target"/> has the <see cref="CustomPlayerEffects.Corroding"/> effect.</param>
    public Scp106AttackedEventArgs(ReferenceHub hub, ReferenceHub target, bool isTraumatized, bool isCorroding)
    {
        Player = Player.Get(hub);
        Target = Player.Get(target);
        IsTraumatized = isTraumatized;
        IsCorroding = isCorroding;
    }

    /// <summary>
    /// Gets the SCP-106 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets the player that is being attacked.
    /// </summary>
    public Player Target { get; }

    /// <summary>
    /// Gets whether the <see cref="Target"/> was killed instantly.
    /// </summary>
    public bool IsTraumatized { get; }

    /// <summary>
    /// Gets whether the <see cref="Target"/> received damage and had the <see cref="CustomPlayerEffects.Corroding"/> effect enabled
    /// instead of being sent to the pocket dimension.
    /// </summary>
    public bool IsCorroding { get; }

    /// <inheritdoc />
    public Player Attacker => Player;
}
