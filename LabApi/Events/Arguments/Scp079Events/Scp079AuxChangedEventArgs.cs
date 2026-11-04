using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;

namespace LabApi.Events.Arguments.Scp079Events;

/// <summary>
/// Represents the arguments for the <see cref="Handlers.Scp079Events.AuxChanged"/> event.
/// </summary>
public class Scp079AuxChangedEventArgs : EventArgs, IPlayerEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Scp079AuxChangedEventArgs"/> class.
    /// </summary>
    /// <param name="hub">The SCP-079 player instance.</param>
    /// <param name="previousAux">The previous SCP-079 auxiliary power.</param>
    /// <param name="newAux">The new SCP-079 auxiliary power.</param>
    public Scp079AuxChangedEventArgs(ReferenceHub hub, float previousAux, float newAux)
    {
        Player = Player.Get(hub);
        PreviousAux = previousAux;
        NewAux = newAux;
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
    public float NewAux { get; }
}
