using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using BaseScp2176Projectile = InventorySystem.Items.ThrowableProjectiles.Scp2176Projectile;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.LostSignalChanged"/> event.
/// </summary>
public class Scp079LostSignalChangedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079LostSignalChangedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="projectile">The projectile that caused the signal loss or restoration.</param>
    /// <param name="lost">Whether signal was lost.</param>
    /// <param name="lockoutDuration">The duration of signal loss in seconds.</param>
    public Scp079LostSignalChangedEventArgs(ReferenceHub hub, BaseScp2176Projectile projectile, bool lost, float lockoutDuration)
    {
        Player = Player.Get(hub);
        Projectile = Scp2176Projectile.Get(projectile);
        Lost = lost;
        LockoutDuration = lockoutDuration;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The projectile that triggered the signal loss or restoration.
    /// </summary>
    public Scp2176Projectile Projectile { get; }

    /// <summary>
    /// Whether signal was lost.
    /// </summary>
    public bool Lost { get; }

    /// <summary>
    /// The duration of signal loss in seconds. 0 (or less) if signal is restored.
    /// </summary>
    /// <remarks>If <see cref="Lost"/> is <see langword="false"/>, this value may be less than 0 if the duration was set by a plugin.</remarks>
    public float LockoutDuration { get; }
}
