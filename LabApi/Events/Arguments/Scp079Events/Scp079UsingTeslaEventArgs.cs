using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.UsingTesla"/> event.
/// </summary>
public class Scp079UsingTeslaEventArgs : EventArgs, IPlayerEvent, ITeslaEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079UsingTeslaEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="tesla">The affected tesla instance.</param>
    public Scp079UsingTeslaEventArgs(ReferenceHub hub, TeslaGate tesla)
    {
        Player = Player.Get(hub);
        Tesla = Tesla.Get(tesla);
        IsAllowed = true;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// Gets or sets the <see cref="Features.Wrappers.Tesla"/> associated with the event.
    /// </summary>
    public Tesla Tesla { get; set; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
