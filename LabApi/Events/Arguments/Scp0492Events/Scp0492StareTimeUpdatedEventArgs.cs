using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp0492Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp0492Events.StareTimeUpdated"/> event.
/// </summary>
public class Scp0492StareTimeUpdatedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp0492StareTimeUpdatedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The zombie player.</param>
    /// <param name="isLooking">Whether the player is looking at any targets.</param>
    public Scp0492StareTimeUpdatedEventArgs(ReferenceHub hub, bool isLooking)
    {
        IsLooking = isLooking;
        Player = Player.Get(hub);
    }

    /// <inheritdoc />
    public Player Player { get; }

    /// <summary>
    /// Gets whether the <see cref="Player"/> is looking at any targets.
    /// </summary>
    public bool IsLooking { get; }
}
