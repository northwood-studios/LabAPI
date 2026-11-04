using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using BaseScp2176Projectile = InventorySystem.Items.ThrowableProjectiles.Scp2176Projectile;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.LostSignalChanging"/> event.
/// </summary>
public class Scp079LostSignalChangingEventArgs : EventArgs, IPlayerEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079LostSignalChangingEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="projectile">The projectile that caused the signal loss or restoration.</param>
    /// <param name="currentlyLost">Whether signal is currently lost.</param>
    /// <param name="lockoutDuration">The duration of signal loss in seconds.</param>
    public Scp079LostSignalChangingEventArgs(ReferenceHub hub, BaseScp2176Projectile projectile, bool currentlyLost, float lockoutDuration)
    {
        Player = Player.Get(hub);
        Projectile = Scp2176Projectile.Get(projectile);
        CurrentlyLost = currentlyLost;
        LockoutDuration = lockoutDuration;
        IsAllowed = true;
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
    /// Whether signal is currently lost.
    /// </summary>
    /// <remarks>If <see langword="true"/>, signal will be restored. Otherwise, signal will be lost.</remarks>
    public bool CurrentlyLost { get; }

    /// <summary>
    /// The duration of signal loss in seconds.
    /// </summary>
    /// <remarks>A value of 0 (or less) will restore signal immediately.</remarks>
    public float LockoutDuration { get; set; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
