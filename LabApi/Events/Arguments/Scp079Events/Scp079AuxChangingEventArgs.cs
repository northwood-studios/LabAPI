using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.AuxChanging"/> event.
/// </summary>
public class Scp079AuxChangingEventArgs : EventArgs, IPlayerEvent, ICancellableEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079AuxChangingEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="previousAux">The previous auxiliary power.</param>
    /// <param name="newAux">The new auxiliary power.</param>
    public Scp079AuxChangingEventArgs(ReferenceHub hub, float previousAux, float newAux)
    {
        Player = Player.Get(hub);
        PreviousAux = previousAux;
        NewAux = newAux;
        IsAllowed = true;
    }

    /// <summary>
    /// The SCP-079 player instance.
    /// </summary>
    public Player Player { get; }

    /// <summary>
    /// The previous auxiliary power.
    /// </summary>
    public float PreviousAux { get; }

    /// <summary>
    /// The new auxiliary power.
    /// </summary>
    public float NewAux { get; set; }

    /// <inheritdoc />
    public bool IsAllowed { get; set; }
}
