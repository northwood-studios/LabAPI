using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.MapToggled"/> event.
/// </summary>
public class Scp079MapToggledEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079MapToggledEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="active">Whether the map is now shown.</param>
    public Scp079MapToggledEventArgs(ReferenceHub hub, bool active)
    {
        Player = Player.Get(hub);
        Active = active;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Whether the map is now shown.
    /// </summary>
    public bool Active { get; }
}
