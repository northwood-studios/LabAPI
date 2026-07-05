using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.PlayerEvents;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.PlayerEvents.OnLeaving"/> event.
/// </summary>
public class PlayerLeavingEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PlayerLeavingEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The player who is leaving.</param>
    public PlayerLeavingEventArgs(ReferenceHub hub)
    {
        Player = Player.Get(hub);
    }

    /// <summary>
    /// Gets the player who is leaving.
    /// </summary>
    public Player Player { get; }
}