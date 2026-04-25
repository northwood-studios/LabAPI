using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.PlayerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.PlayerEvents.UnlockingWarheadButton"/> event.
/// </summary>
public class PlayerUnlockingWarheadButtonEventArgs : EventArgs, IPlayerEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerUnlockingWarheadButtonEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The player who unlocking the warhead button.</param>
    /// <param name="canOpen">Whether the warhead button can be opened.</param>
    public PlayerUnlockingWarheadButtonEventArgs(ReferenceHub hub, bool canOpen)
    {
        Player = Player.Get(hub);
        IsAllowed = true;
        CanOpen = canOpen;
    }

    /// <summary>
    /// Gets the player who is unlocking the warhead button.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets whether the player can open the warhead button.
    /// </summary>
    public bool CanOpen { get; set; }

    /// <inheritdoc/>
    public bool IsAllowed { get; set; }
}
